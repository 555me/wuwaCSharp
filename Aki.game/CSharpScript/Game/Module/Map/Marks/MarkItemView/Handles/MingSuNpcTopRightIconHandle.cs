using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.MingSu;

namespace CSharpScript.Game.Module.Map.Marks.MarkItemView.Handles;

public class MingSuNpcTopRightIconHandle : MarkItemTopRightIconHandle
{
	public MingSuNpcTopRightIconHandle(IMarkItemComponentContext context)
		: base(context)
	{
	}

	protected override void OnUpdate()
	{
		CSharpScript.Game.Module.Map.Marks.MarkItem.MarkItem markItem = Context.MarkItem;
		if (MapModel.Instance.IsMarkDisable(Context.MarkItem.MarkId, Context.MarkItem.IsMarkDisabled()))
		{
			SetVisible(active: true);
			markItem.TopRightIconPath = UiResourceConfig.Instance.GetResourcePath("SP_MarkBlock");
			Context.SetSpriteByPathAction(markItem.TopRightIconPath, Context.TopRightIconSprite, setSize: false);
			return;
		}
		IMarkConfig config = Context.MarkItem.Config;
		if (config == null)
		{
			SetVisible(active: false);
			return;
		}
		EMarkRelativeType value = config.RelativeType.Value;
		EMarkRelativeSubType value2 = config.RelativeSubType.Value;
		bool flag = false;
		if (value == EMarkRelativeType.LevelPlay && value2 == EMarkRelativeSubType.DarkCoastDelivery)
		{
			int value3 = config.RelativeId.Value;
			flag = MingSuModel.Instance.GetDarkCoastDeliveryDataByLevelPlayId(value3).GetDarkCoastDeliveryGuardState() == MingSuDefine.EDarkCoastDeliveryLevelDataState.Received;
			if (flag)
			{
				markItem.TopRightIconPath = UiResourceConfig.Instance.GetResourcePath("SP_ComIconFinish");
				Context.SetSpriteByPathAction(markItem.TopRightIconPath, Context.TopRightIconSprite, setSize: false);
			}
		}
		SetVisible(flag);
	}
}
