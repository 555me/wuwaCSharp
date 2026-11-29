using System;
using Aki.Game.NewWorld.Character.Role.Mecha.Stunt;
using Cysharp.Threading.Tasks;

namespace Aki.Game.NewWorld.Player.Component;

public class MechaStuntSessionComponent : EntityComponent, IMechStuntService
{
	private readonly MechStuntSkillDriver SkillDriver = new MechStuntSkillDriver();

	private MechStuntSession? CurrentSession;

	private long NextSessionToken;

	public override bool NeedClearInternal => true;

	public bool BeginStunt(MechStuntConfig config)
	{
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentSession != null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("SessionToken", CurrentSession.Token);
			buffer[1] = ("State", CurrentSession.State);
			instance.Warn((ELogModule)357, (ELogAuthor)80, "机甲特技会话已存在,拒绝重复触发", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		int? num = SkillDriver.ResolveSkillId(config.StuntType);
		if (!num.HasValue)
		{
			return false;
		}
		WorldEntity worldEntity = CharacterUtils.GetPlayerMecha()?.Entity;
		CharacterSkillComponent characterSkillComponent = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<CharacterSkillComponent>() : null);
		if (worldEntity == null || characterSkillComponent == null)
		{
			Log.Instance.Error((ELogModule)357, (ELogAuthor)80, "机甲特技触发失败,机甲实体或技能组件缺失", new ReadOnlySpan<(string, object)>(("HasMecha", (object)(worldEntity != null))));
			return false;
		}
		long token = ++NextSessionToken;
		MechStuntSession mechStuntSession = (CurrentSession = new MechStuntSession(token, num.Value, config));
		UniTaskExtensions.ContinueWith<bool>(characterSkillComponent.BeginSkillAsync(num.Value, new SkillParam
		{
			Reason = "LeisureInteract行为触发机甲特技"
		}), (Action<bool>)((bool _) =>
		{
			OnStuntSkillCompleted(token);
		}));
		mechStuntSession.Activate();
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
		buffer2[0] = ("SessionToken", token);
		buffer2[1] = ("SkillId", num.Value);
		buffer2[2] = ("StuntType", config.StuntType);
		instance2.Info((ELogModule)357, (ELogAuthor)80, "机甲特技会话创建成功", (ReadOnlySpan<(string, object)>)buffer2);
		return true;
	}

	public bool TryGetStuntConfig(out MechStuntConfig config)
	{
		config = null;
		if (CurrentSession == null || CurrentSession.State == EMechStuntSessionState.Closed)
		{
			return false;
		}
		config = CurrentSession.Config;
		return true;
	}

	protected override bool OnClear()
	{
		ClearSession("component cleared");
		return ((EntityComponent)this).OnClear();
	}

	private void OnStuntSkillCompleted(long token)
	{
		MechStuntSession? currentSession = CurrentSession;
		if (currentSession != null && currentSession.Token == token)
		{
			ClearSession("skill completed");
		}
	}

	private void ClearSession(string reason)
	{
		MechStuntSession currentSession = CurrentSession;
		if (currentSession != null)
		{
			currentSession.Close();
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("SessionToken", currentSession.Token);
			buffer[1] = ("SkillId", currentSession.SkillId);
			buffer[2] = ("Reason", reason);
			instance.Info((ELogModule)357, (ELogAuthor)80, "机甲特技会话关闭", (ReadOnlySpan<(string, object)>)buffer);
			CurrentSession = null;
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		MechaStuntSessionComponent mechaStuntSessionComponent = (MechaStuntSessionComponent)(object)componentTemplate;
		if (mechaStuntSessionComponent.SkillDriver != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SkillDriver), "SkillDriver"))
		{
			return false;
		}
		if (mechaStuntSessionComponent.CurrentSession == null)
		{
			CurrentSession = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CurrentSession), "CurrentSession"))
		{
			return false;
		}
		NextSessionToken = mechaStuntSessionComponent.NextSessionToken;
		return true;
	}
}
