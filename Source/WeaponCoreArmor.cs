using ProtoBuf;
using Sandbox.ModAPI;
using VRage.Game.Components;

namespace HeavyTurretMounts
{
    // WeaponCore knows heavy armor by block name, and these names don't match, so the mod tells it. Without WeaponCore nothing listens.
    [MySessionComponentDescriptor(MyUpdateOrder.NoUpdate)]
    public class WeaponCoreArmor : MySessionComponentBase
    {
        private const long DefinitionsChannel = 7771;
        private const long RequestChannel = 7772;

        private byte[] _message;

        public override void LoadData()
        {
            _message = MyAPIGateway.Utilities.SerializeToBinary(CreateDefinitions());

            // Send now and on request, because either mod can load first.
            MyAPIGateway.Utilities.RegisterMessageHandler(RequestChannel, OnRequest);
            SendDefinitions();
        }

        protected override void UnloadData()
        {
            MyAPIGateway.Utilities.UnregisterMessageHandler(RequestChannel, OnRequest);
        }

        public static ContainerDefinition CreateDefinitions()
        {
            return new ContainerDefinition
            {
                ArmorDefs = new[]
                {
                    new ArmorDefinition
                    {
                        SubtypeIds = new[] { "GVK_HeavyTurretMount_3x3x1", "GVK_HeavyTurretMount_5x5x1" },
                        Kind = ArmorType.Heavy,
                    },
                },
            };
        }

        private void OnRequest(object message)
        {
            if (message == null)
                SendDefinitions();
        }

        private void SendDefinitions()
        {
            MyAPIGateway.Utilities.SendModMessage(DefinitionsChannel, _message);
        }
    }

    // The parts of WeaponCore's definitions this mod uses. WeaponCore reads fields by number, so the numbers and enum order must match its CoreDefinitions.cs.
    [ProtoContract]
    public class ContainerDefinition
    {
        [ProtoMember(2)] public ArmorDefinition[] ArmorDefs;
    }

    [ProtoContract]
    public class ArmorDefinition
    {
        [ProtoMember(1)] public string[] SubtypeIds;
        [ProtoMember(2)] public ArmorType Kind;
    }

    public enum ArmorType
    {
        Light,
        Heavy,
    }
}
