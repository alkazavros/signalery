using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Conventions;
using MongoDB.Bson.Serialization.IdGenerators;
using MongoDB.Bson.Serialization.Serializers;
using PresetShare.Api.Domain.Devices;
using PresetShare.Api.Domain.Presets;

namespace PresetShare.Api.Infrastructure.Persistence.Mongo
{
    public static class MongoMappings
    {
        public static void Register()
        {
            RegisterConventions();
            RegisterDeviceMappings();
            RegisterPresetMappings();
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

            RegisterSubClass<NumberParameter>("number");
            RegisterSubClass<BoolParameter>("boolean");
            RegisterSubClass<EnumParameter>("enum");
        }

        private static void RegisterPresetMappings()
        {
            if (!BsonClassMap.IsClassMapRegistered(typeof(Preset)))
            {
                BsonClassMap.RegisterClassMap<Preset>(classMap =>
                {
                    classMap.AutoMap();

                    classMap.MapIdMember(preset => preset.Id)
                        .SetSerializer(new StringSerializer(BsonType.ObjectId))
                        .SetIdGenerator(StringObjectIdGenerator.Instance);
                });
            }

            if (!BsonClassMap.IsClassMapRegistered(typeof(PresetDevice)))
            {
                BsonClassMap.RegisterClassMap<PresetDevice>(classMap =>
                {
                    classMap.AutoMap();
                    classMap.SetIdMember(null);
                    classMap
                        .MapMember(d => d.Id)
                        .SetElementName("id");
                });
            }

            if (!BsonClassMap.IsClassMapRegistered(typeof(ParameterValue)))
            {
                BsonClassMap.RegisterClassMap<ParameterValue>(classMap =>
                {
                    classMap.AutoMap();
                    classMap.SetIsRootClass(true);
                    classMap.SetDiscriminator("parameter");
                });
            }

            RegisterSubClass<NumberParameterValue>("number");
            RegisterSubClass<BoolParameterValue>("boolean");
            RegisterSubClass<EnumParameterValue>("enum");
        }

        private static void RegisterSubClass<TParameter>
            (string discriminator) where TParameter : class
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
