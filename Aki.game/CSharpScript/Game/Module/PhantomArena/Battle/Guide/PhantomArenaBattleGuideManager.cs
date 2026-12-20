using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.PhantomArena.Battle.View;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Guide;

public class PhantomArenaBattleGuideManager
{
	private IPhantomArenaTabViewModelBase CurrentGuideData;

	private IPhantomArenaGuideFunc GuideInterface;

	private bool HasNextGuide;

	protected PhantomArenaBattleProxy Proxy;

	public bool InGuiding
	{
		get
		{
			if (CurrentGuideData == null)
			{
				return HasNextGuide;
			}
			return true;
		}
	}

	public PhantomArenaBattleGuideManager(PhantomArenaBattleProxy proxy)
	{
		Proxy = proxy;
	}

	public void RegisterGuideInterface(IPhantomArenaGuideFunc guideInterface)
	{
		GuideInterface = guideInterface;
	}

	public void RegisterBehaviorTreeGuideData(BvbPlayerOperationConstraint param)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		EBvbPlayerOperationType type = param.EnableOperation.Type;
		CurrentGuideData = PhantomArenaBattleGuideFactory.GetGuideData(type, param);
		HasNextGuide = param.IsTheLast != true;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("Type", type);
		buffer[1] = ("HasNextGuide", HasNextGuide);
		instance.Info((ELogModule)272, (ELogAuthor)10, "行为引导操作限制", (ReadOnlySpan<(string, object)>)buffer);
	}

	public bool CheckCanExecuteAndShowFailTips(EBvbPlayerOperationType type, params object[] params_)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentGuideData == null && !HasNextGuide)
		{
			return true;
		}
		if (CurrentGuideData == null && HasNextGuide)
		{
			ShowGuideTips();
			return false;
		}
		if (CurrentGuideData.Type != type)
		{
			ShowGuideTips();
			return false;
		}
		if (!CurrentGuideData.CheckCanExecute(params_))
		{
			ShowGuideTips();
			return false;
		}
		return true;
	}

	public bool CheckInGuideAndShowTips()
	{
		if (InGuiding)
		{
			ShowGuideTips();
			return true;
		}
		return false;
	}

	public void FinishCurrentGuide()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentGuideData != null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Type", CurrentGuideData.Type);
			buffer[1] = ("HasNextGuide", HasNextGuide);
			instance.Info((ELogModule)272, (ELogAuthor)10, "行为引导操作限制完成", (ReadOnlySpan<(string, object)>)buffer);
			CurrentGuideData = null;
			if (GuideInterface != null)
			{
				GuideInterface.FinishCurrentGuide();
				GuideInterface = null;
			}
		}
	}

	public void TryExitCurrentGuide()
	{
		if (CurrentGuideData != null && GuideInterface != null)
		{
			GuideInterface.ExitCurrentGuide();
			GuideInterface = null;
		}
	}

	public void TryCacheGuideData(EBvbPlayerOperationType type, params object[] params_)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentGuideData != null && CurrentGuideData.Type == type)
		{
			CurrentGuideData.CacheGuideData(params_);
		}
	}

	public void TryFinishGuideByType(EBvbPlayerOperationType type, params object[] params_)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentGuideData != null && CurrentGuideData.Type == type && CurrentGuideData.CheckCanFinishGuide(params_))
		{
			FinishCurrentGuide();
		}
	}

	public void ShowGuideTips()
	{
		if (CurrentGuideData != null)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId(CurrentGuideData.Tips);
		}
		else if (HasNextGuide)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Text_BvBPlayerOperationForbidden_Text");
		}
	}
}
