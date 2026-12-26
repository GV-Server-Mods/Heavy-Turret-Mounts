using System.Linq;
using Sandbox.Definitions;
using VRage.Game;
using VRage.Game.Components;
using VRage.Game.ModAPI;

namespace HeavyTurretMounts.Tests
{
    // Where a block sits in the G-menu, what unlocks it and which block limit it counts toward: only the loaded definitions know, so setk has no value for them.
    [MySessionComponentDescriptor(MyUpdateOrder.NoUpdate)]
    public class MenuCommands : SETestKit.ModCommands
    {
        protected override void Register()
        {
            Adds<IMyCubeBlock>("menu.position", "the block's home page slot in the G-menu, X,Y (-1,-1: none)", block =>
            {
                var definition = MyDefinitionManager.Static.GetCubeBlockDefinition(block.BlockDefinition);
                var slot = MyDefinitionManager.Static.GetCubeBlockScreenPosition(MyDefinitionManager.Static.GetDefinitionGroup(definition.BlockPairName));
                return slot.X + "," + slot.Y;
            });
            Adds<IMyCubeBlock>("menu.tabs", "the G-menu tabs that list the block", block =>
            {
                string id = ((MyDefinitionId)block.BlockDefinition).ToString().Replace("MyObjectBuilder_", "");
                return string.Join(",", MyDefinitionManager.Static.GetCategories().Values.Where(c => c.ItemIds.Contains(id)).Select(c => c.Name.Split('_').Last()).OrderBy(n => n));
            });
            Adds<IMyCubeBlock>("assembler.listed", "whether the assembler's Large Blocks tab lists the block's parts", block =>
                MyDefinitionManager.Static.GetBlueprintClass("LargeBlocks").Any(b => b.Id.SubtypeName == ((MyDefinitionId)block.BlockDefinition).ToString().Replace("MyObjectBuilder_", "")));
            Adds<IMyCubeBlock>("unlocked.by", "the progression groups that unlock the block", block =>
            {
                var research = MyDefinitionManager.Static.GetResearchBlock(block.BlockDefinition);
                return research == null ? "none" : string.Join(",", research.UnlockedByGroups);
            });
            Adds<IMyCubeBlock>("limit.group", "the block-limit group the block counts toward", block =>
            {
                var tag = MyDefinitionManager.Static.GetCubeBlockDefinition(block.BlockDefinition).TagDefinition;
                return tag == null ? "none" : tag.Tag;
            });
        }
    }
}
