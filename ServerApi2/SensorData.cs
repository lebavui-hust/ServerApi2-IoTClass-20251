using System.ComponentModel.DataAnnotations.Schema;

namespace ServerApi2
{
    public class SensorData
    {
        public int id { get; set; }
        public string? name { get; set; }
        public double? value { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public DateTime? receive_time { get; set; }
    }
}
