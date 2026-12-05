using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.FlagChallenge;

public class FlagChallengeBuffActiveTips : UiTickViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CShowNextBuff_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FlagChallengeBuffActiveTips _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FlagChallengeBuffActiveTips flagChallengeBuffActiveTips = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = flagChallengeBuffActiveTips.PlaySequenceAsync("Close");
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowNextBuff_003Ed__23>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				FlagChallengeBuffActiveTipsInfo flagChallengeBuffActiveTipsInfo = null;
				if (flagChallengeBuffActiveTips.ShowBuffList.Count > 0)
				{
					flagChallengeBuffActiveTipsInfo = flagChallengeBuffActiveTips.ShowBuffList[0];
					flagChallengeBuffActiveTips.ShowBuffList.RemoveAt(0);
				}
				if (flagChallengeBuffActiveTipsInfo == null)
				{
					flagChallengeBuffActiveTips.CloseMe();
				}
				else
				{
					flagChallengeBuffActiveTips.PlaySequence("Start");
					flagChallengeBuffActiveTips.UpdateData(flagChallengeBuffActiveTipsInfo);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	public float TipCountDown;

	public List<FlagChallengeBuffActiveTipsInfo> ShowBuffList = new List<FlagChallengeBuffActiveTipsInfo>();

	public FlagChallengeBuffActiveTipsInfo? CurShowInfo;

	private FlagChallengeData? Data;

	public new FlagChallengeBuffActiveTipsParams? OpenParam => base.OpenParam as FlagChallengeBuffActiveTipsParams;

	public FlagChallengeBuffActiveTips(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUISprite)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIText)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		int activityId = OpenParam.ActivityId;
		Data = FlagChallengeModel.Instance.GetFlagChallengeData(activityId);
		ShowBuffList = Data.GetBuffActiveTipsList();
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		UUIItem? item2 = GetItem(5);
		if (item2 != null)
		{
			item2.SetUIActive(true);
		}
		UUIItem? item3 = GetItem(4);
		if (item3 != null)
		{
			item3.SetUIActive(false);
		}
		FlagChallengeBuffActiveTipsInfo flagChallengeBuffActiveTipsInfo = null;
		if (ShowBuffList.Count > 0)
		{
			flagChallengeBuffActiveTipsInfo = ShowBuffList[0];
			ShowBuffList.RemoveAt(0);
		}
		if (flagChallengeBuffActiveTipsInfo == null)
		{
			CloseMe();
		}
		else
		{
			UpdateData(flagChallengeBuffActiveTipsInfo);
		}
	}

	protected override void OnBeforeDestroy()
	{
		Data?.ClearBuffActiveTipsList();
	}

	public void UpdateData(FlagChallengeBuffActiveTipsInfo buffInfo)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		CurShowInfo = buffInfo;
		if (CurShowInfo == null)
		{
			CloseMe();
			return;
		}
		TipCountDown = FlagChallengeConfig.Instance.GetBuffShowTime();
		FlagChallengeBuffData buffData = Data.GetBuffData(CurShowInfo.BuffId);
		if (buffData != null)
		{
			UUIText? text = GetText(1);
			FlagChallengeRoleBuff config = buffData.Config;
			text.ShowTextNew(config.BuffName);
			UUIText? text2 = GetText(2);
			config = buffData.Config;
			text2.ShowTextNew(config.BuffDesc);
			UpdateState();
		}
	}

	public void UpdateState()
	{
		switch (CurShowInfo.State)
		{
		case EFlagChallengeBuffStatus.Active:
			SetStateActive();
			break;
		case EFlagChallengeBuffStatus.TempActive:
			SetStateTempActive();
			break;
		case EFlagChallengeBuffStatus.NotActive:
			SetStateNotActive();
			break;
		}
	}

	public void SetStateActive()
	{
		SetLockShow(show: false);
		SetTagName("Morale_title_24");
		SetTagBg("SP_ItemNewBg");
		SetCheckState(9);
		SetInvalidLine(show: false);
		SetTitleChangeColor(useChangeColor: false);
	}

	public void SetStateTempActive()
	{
		SetLockShow(show: true);
		SetTagName("Morale_title_25");
		SetTagBg("SP_ItemNewBg");
		SetCheckState(9);
		SetInvalidLine(show: false);
		SetTitleChangeColor(useChangeColor: false);
	}

	public void SetStateNotActive()
	{
		SetLockShow(show: false);
		SetTagName("Morale_title_26");
		SetTagBg("SP_InvalidationBg");
		SetCheckState(10);
		SetInvalidLine(show: true);
		SetTitleChangeColor(useChangeColor: true);
	}

	private void SetLockShow(bool show)
	{
		GetItem(7).SetUIActive(show);
	}

	private void SetTagName(string key)
	{
		UUIText? text = GetText(8);
		if (text != null)
		{
			text.ShowTextNew(key);
		}
	}

	private void SetTagBg(string resId)
	{
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resId);
		UUISprite sprite = GetSprite(6);
		SetSpriteByPath(resourcePath, sprite, setSize: false);
	}

	private void SetCheckState(int index)
	{
		foreach (int item in new List<int> { 9, 10 })
		{
			GetItem(item).SetUIActive(item == index);
		}
	}

	private void SetInvalidLine(bool show)
	{
		GetItem(11).SetUIActive(show);
	}

	private void SetTitleChangeColor(bool useChangeColor)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(1);
		if (text != null)
		{
			bool flag = useChangeColor;
			Nullable val = ((UUIItem)text).changeColor;
			((UUIItem)text).SetChangeColor(flag, ref val);
		}
	}

	protected override void OnTick(float delta)
	{
		if (!(TipCountDown <= 0f))
		{
			TipCountDown -= delta;
			if (TipCountDown <= 0f)
			{
				CloseViewOrShowNextData();
			}
		}
	}

	private void CloseViewOrShowNextData()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (ShowBuffList.Count > 0)
		{
			ShowNextBuff();
		}
		else
		{
			CloseMe();
		}
	}

	[AsyncStateMachine(typeof(_003CShowNextBuff_003Ed__23))]
	private UniTask ShowNextBuff()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CShowNextBuff_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowNextBuff_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
