# Scalable Media Server : Mediamtx

#### Jira Issue : http://192.168.112.75:8081/browse/SS2-751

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
 