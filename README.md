# Scalable Media Server : Mediamtx

#### Jira Issue : http://192.168.112.75:8081/browse/SS2-751

[![Docker Image CI](https://github.com/phadkeSharanMatrixComsec/scalable-mediatmx/actions/workflows/docker-image.yml/badge.svg)](https://github.com/phadkeSharanMatrixComsec/scalable-mediatmx/actions/workflows/docker-image.yml)

[![.NET build](https://github.com/phadkeSharanMatrixComsec/scalable-mediatmx/actions/workflows/dotnet.yml/badge.svg)](https://github.com/phadkeSharanMatrixComsec/scalable-mediatmx/actions/workflows/dotnet.yml)

## Component Diagram

<img src="docs/ComponentDiagram.png" alt="Component Diagram" width="1080" height="720">


## Components


1. Prometheus Service:
    - Responsible for scraping data from container metrics(from cadvisor) and node metrics(from node exporter)
    - Metrics are used for deciding Optimal Mediamtx instance to assign the new Stream

2. Docker Remote API: 
    - Used for collecting data regarding Docker Swarm Cluster
    - Get active Docker Swarm Nodes
    - Get active Mediamtx Instances

3. StateStore:
    - Redis is used to maintain application state
    - State container the Path to rtspURL and the Path to Gateway destination mappings

4. Mediamanager WebAPI:
    - Consists of mediamanager and the Yarp gateway
    - Mediamanager takes data from docker service, prom service and state store to decide placement of new Stream
    - Yarp Gateway responsible for intelligently proxying stream reads to purticular mediamtx instance
    - It act as entrypoint for the client to view streams



## State Model 

1. Mediamtx Namespace : To Store Path and Rtsp Mapping

- mediamtx:pathname : rtspurl
- Eg mediamtx:cam1 : rtsp://localhost:8554/cam1


2. Gateway Namespace : To Store Path and Gateway Destination mapping

- mediamtx:pathname : destinationId
- Eg mediamtx:cam1 : qweqweqweqweqwe

- Here the Docker Swarm NodeId is used as destination ID as Single mediamtx instance is present per Node

## Flow

1. Application Startup (Apply existing state in Redis)

- Fetch Active Nodes and Active Mediamtx Instance Data from Docker Remote API
- Fetch all paths configured in State Store
- Update Gateway Destinations based on Active Nodes
- Find Optimal MediamtxInstance based on Prometheus Queries : Here using container_memory_usage_bytes
- Apply each path to the respective Optimal Mediamtx Instance using Mediamtx API 
- Update State store with corresponding Gatway Entries for each path
    - Eg mediamtx: cam1 : rtsp://localhost:8554/cam1 ----->>> gateway:cam1 : "jminpy9hvrn0fyy5030i1kp5j"

Application is now in the Ready State with all prestored paths assigned to mediamtx instances


2. Add New Stream

- Client hits AddStream Endpoint with rtspurl Data
- Generate unique path for new rtsp stream
- Store PATH:RTSP mapping in Redis
- Find Optimal Mediamtx Instance for path using PromQuery
- Apply new path config to Optimal Mediamtx Instance
- update State Store with corresponding Gateway entry
- Return HLS/WebRTC url where stream will be accessible back to client

3. Stream Read

- Client Tries Reading stream from path returned from Add New Stream Endpoint or Existing Path
        - Eg http://localhost:8888/cam1

- Request Reaches the YARP gateway
- Custom Load Balancing policy is defined which proxies request between Destinations (Mediamtx Instances) Defined at startup
- The policy reads mapping from Gateway namespace and proxies request the relevant destination
    - Eg Gateway mapping : gateway:cam1 : "jminpy9hvrn0fyy5030i1kp5j"
    - Eg gatway Config : "jminpy9hvrn0fyy5030i1kp5j" : Address : 192.168.111.102
    - So The Request is forwarded AS
        - http://localhost:8888/cam1 ----->>> http://192.168.111.102:8888/cam1




 
