using System;
using AkiClient.Game.Aki.Data.Fight.Struct;
using UnrealEngine;

public class QteExecution : InitExecution
{
	private float NeedEnergy;

	private bool AllowChangeRole;

	public QteExecution(RequireAndLimits requireAndLimits)
		: base(requireAndLimits)
	{
	}

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		NeedEnergy = ((extraEffectParameters_ != null && extraEffectParameters_.Length != 0) ? float.Parse(extraEffectParameters_[0]) : 0f);
		if (extraEffectParameters_ != null && extraEffectParameters_.Length > 1 && !string.IsNullOrEmpty(extraEffectParameters_[1]))
		{
			AllowChangeRole = int.Parse(extraEffectParameters_[1]) > 0;
		}
	}

	public override object? OnExecute(params object[] args)
	{
		Entity ownerEntity = OwnerEntity;
		if (ownerEntity == null || !((ObjectBase)ownerEntity).Valid || !ownerEntity.IsInit)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("buffId", BuffId);
			buffer[1] = ("持有者", OwnerBuffComponent?.GetDebugName());
			instance.Warn((ELogModule)35, (ELogAuthor)49, "执行Qte额外效果时，Buff持有者不合法", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		int id = ((ObjectBase)ownerEntity).Id;
		SceneTeamItem teamItem = SceneTeamModel.Instance.GetTeamItem(id, new GetTeamItemOptions
		{
			ParamType = ETeamParamType.EntityId
		});
		if (teamItem == null || !teamItem.IsMyRole())
		{
			return null;
		}
		WorldEntity worldEntity = SceneTeamModel.Instance.GetCurrentEntity?.Entity;
		if (worldEntity == null || !((ObjectBase)worldEntity).Valid || !((Entity)worldEntity).IsInit)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("buffId", BuffId);
			buffer2[1] = ("持有者", OwnerBuffComponent?.GetDebugName());
			instance2.Warn((ELogModule)35, (ELogAuthor)49, "执行Qte额外效果时，编队当前角色不合法", (ReadOnlySpan<(string, object)>)buffer2);
			return null;
		}
		if (id == ((ObjectBase)worldEntity).Id)
		{
			return null;
		}
		SQteTag sQteTag = ownerEntity.GetComponent<RoleQteComponent>()?.GetQteTagData();
		if ((UnrealScriptStructProxy)(object)sQteTag == (UnrealScriptStructProxy)null)
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
			buffer3[0] = ("buffId", BuffId);
			buffer3[1] = ("持有者", OwnerBuffComponent?.GetDebugName());
			instance3.Warn((ELogModule)35, (ELogAuthor)49, "执行Qte额外效果时，Buff持有者无Qte配置", (ReadOnlySpan<(string, object)>)buffer3);
			return null;
		}
		if (!AllowChangeRole && (sQteTag.ChangeRole || sQteTag.ChangeRoleOnQte))
		{
			return null;
		}
		bool flag = NeedEnergy > 0f;
		BaseTagComponent component = ((Entity)worldEntity).GetComponent<BaseTagComponent>();
		if (component == null)
		{
			return null;
		}
		if (!flag)
		{
			component.TagContainer.UpdateExactTag(ETagChannel.BattleBuff, GameplayTagDefine.EGameplayTagId["功能.功能制作.QTE.激活QTE.不消耗能量"], 1);
		}
		try
		{
			CooperationController.Instance.TryCooperate(teamItem.GetCreatureDataId());
		}
		catch (Exception ex)
		{
			Log instance4 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer4 = default;
			buffer4[0] = ("CreatureDataId", teamItem.GetCreatureDataId());
			buffer4[1] = ("Error", ex.Message);
			instance4.ErrorWithStack((ELogModule)35, (ELogAuthor)49, "执行Qte额外效果出现异常", ex, (ReadOnlySpan<(string, object)>)buffer4);
		}
		if (!flag)
		{
			component.TagContainer.UpdateExactTag(ETagChannel.BattleBuff, GameplayTagDefine.EGameplayTagId["功能.功能制作.QTE.激活QTE.不消耗能量"], -1);
		}
		return null;
	}
}
