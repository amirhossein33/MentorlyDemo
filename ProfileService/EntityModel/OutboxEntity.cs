using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProfileService.EntityModel
{
    public class OutboxEntity
    {
        [NotMapped]
        [BsonIgnore]
        public const string CollectionName = "Outbox";

        public ObjectId Id { get; set; }

        public string Task { get; set; } = string.Empty;

        public string TaskType { get; set; } = string.Empty;

        public OutboxStates State { get; set; }

        public enum OutboxStates
        {
            Initialized = 0,
            Completed = 1,
            Error = 2,
            Ignore = 3,
            Processing = 4
        }
    }
}
