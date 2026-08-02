using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Conventions;
using MongoDB.Bson.Serialization.IdGenerators;
using MongoDB.Bson.Serialization.Serializers;
using PresetShare.Api.Domain.Devices;

namespace PresetShare.Api.Infrastructure.Persistence.Mongo
{
    public static class MongoMappings
    {
        public static void Register()
        {
            RegisterConventions();
            RegisterDeviceMappings();
        }

        // Conventions for all application classes
        private static void RegisterConventions()
        {
            var conventionPack = new ConventionPack
            {
                new CamelCaseElementNameConvention(),
                new EnumRepresentationConvention(BsonType.String)
            };

            ConventionRegistry.Register("PresetShare conventions", conventionPack, _ => true);
        }

        private static void RegisterDeviceMappings()
        {
            if (!BsonClassMap.IsClassMapRegistered(typeof(Device)))
            {
                BsonClassMap.RegisterClassMap<Device>(classMap =>
                {
                    classMap.AutoMap();


                    classMap.MapIdMember(device => device.Id)
                        .SetSerializer(new StringSerializer(BsonType.ObjectId))
                        .SetIdGenerator(StringObjectIdGenerator.Instance);
                });
            }

            if (!BsonClassMap.IsClassMapRegistered(typeof(DeviceParameter)))
            {
                BsonClassMap.RegisterClassMap<DeviceParameter>(classMap =>
                {
                    classMap.AutoMap();
                    classMap.SetIsRootClass(true);
                    classMap.SetDiscriminator("parameter");
                });
            }

            RegisterParameterMap<NumberParameter>("number");
            RegisterParameterMap<BoolParameter>("boolean");
            RegisterParameterMap<EnumParameter>("enum");
        }

        private static void RegisterParameterMap<TParameter>
            (string discriminator) where TParameter : DeviceParameter
        {
            if (BsonClassMap.IsClassMapRegistered(typeof(TParameter)))
            {
                return;
            }

            BsonClassMap.RegisterClassMap<TParameter>(classMap =>
            {
                classMap.AutoMap();
                classMap.SetDiscriminator(discriminator);
            });
        }
    }
}
