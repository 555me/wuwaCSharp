namespace CSharpScript.Game.Module.Map.MapDefine;

public class QuestMarkCreateInfo : DynamicMarkCreateInfo
{
	public long TreeId => ((QuestMarkCreateParams)CreateParams).TreeId;

	public int NodeId => ((QuestMarkCreateParams)CreateParams).NodeId;

	public bool IsBoundToParentQuest => ((QuestMarkCreateParams)CreateParams).IsBoundToParentQuest == true;

	public QuestMarkCreateInfo(QuestMarkCreateParams @params)
		: base(PreprocessParams(@params))
	{
	}

	private static QuestMarkCreateParams PreprocessParams(QuestMarkCreateParams @params)
	{
		if (@params.MapAndDungeonInfo != null)
		{
			@params.MapAndDungeonInfo.MapConfigId = @params.MapAndDungeonInfo.DungeonId;
		}
		return @params;
	}
}
