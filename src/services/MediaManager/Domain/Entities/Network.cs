using System.ComponentModel.DataAnnotations.Schema;
using Lib.Entities;

namespace Domain.Entities
{

    public class NetworkConfig : ConnectionInfo
    {

        // Navigation property
        [ForeignKey("DeviceId")]
        public virtual DeviceConfig? Device { get; set; }

    }

}
