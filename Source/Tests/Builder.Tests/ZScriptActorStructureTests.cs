using CodeImp.DoomBuilder.Data;
using CodeImp.DoomBuilder.ZDoom;
using System.Text;

namespace Builder.Tests
{
	public class ZScriptActorStructureTests
	{
		private static ZScriptActorStructure CreateActorFromDefaults(string defaults)
		{
			string content = "class MyActor : Actor { Default { " + defaults + " } }";
			var stream = new MemoryStream(Encoding.UTF8.GetBytes(content));
			var data = new TextResourceData(stream, new DataLocation(DataLocation.RESOURCE_DIRECTORY, String.Empty, false, false, false, []), "none");

			// This sets up the stream and finds the class. The class body is parsed afterwards
			var parser = new ZScriptParser();
			Assert.True(parser.Parse(data, true), parser.ErrorDescription);

			stream.Position = content.IndexOf('{');
			var actor = new ZScriptActorStructure(parser, null, "MyActor", null, "Actor");
			Assert.False(parser.HasError, parser.ErrorDescription);

			return actor;
		}

		[Theory]
		[InlineData("", false)]
		[InlineData("+SOLID", true)]
		[InlineData("Monster;", true)]
		[InlineData("Radius 20; Monster; +FLOORCLIP", true)]
		// The last one wins
		[InlineData("Monster; -SOLID", false)]
		[InlineData("-SOLID Monster;", true)]
		[InlineData("Monster; ClearFlags;", false)]
		[InlineData("Projectile;", false)]
		public void ZScriptActor_Defaults_ShouldSetSolidFlag(string defaults, bool solid)
		{
			var actor = CreateActorFromDefaults(defaults);

			Assert.Equal(solid, actor.GetFlagValue("solid", false));
		}

		[Theory]
		[InlineData("", true)]
		[InlineData("Health 100;", true)]
		[InlineData("-SOLID", false)]
		// Dead monsters inherit from the living ones, but are not solid
		[InlineData("Skip_Super;", false)]
		[InlineData("ClearFlags;", false)]
		[InlineData("Skip_Super; +SOLID", true)]
		public void ZScriptActor_InheritedFromMonster_ShouldSetSolidFlag(string defaults, bool solid)
		{
			var actor = CreateActorFromDefaults(defaults);
			actor.baseclass = CreateActorFromDefaults("Monster;");

			Assert.Equal(solid, actor.GetFlagValue("solid", false));
		}
	}
}
