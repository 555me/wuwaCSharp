using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Morale;

public class MoraleBuffActiveTips(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private class EChildType
	{
		public const int TextTitle = 1;

		public const int TextDes = 2;

		public const int PanelHaveTitle = 3;

		public const int PanelNoTitle = 4;

		public const int ItemTagNew = 5;

		public const int SpriteTagBg = 6;

		public const int PanelClockIcon = 7;

		public const int TxtNew = 8;

		public const int ItemCheck = 9;

		public const int ItemInvalid = 10;

		public const int ItemInvalidLine = 11;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CShowNextBuff_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoraleBuffActiveTips _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoraleBuffActiveTips moraleBuffActiveTips = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = moraleBuffActiveTips.PlaySequenceAsync("Close");
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowNextBuff_003Ed__21>(ref val2, ref this);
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
				moraleBuffActiveTips.PlaySequence("Start");
				moraleBuffActiveTips.UpdateData();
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

	public List<MoraleBuffActiveTipsInfo> ShowBuffList = new List<MoraleBuffActiveTipsInfo>();

	public MoraleBuffActiveTipsInfo? CurShowInfo;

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
		ShowBuffList = MoraleModel.Instance.BuffActiveTipsList;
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
	}

	protected override void OnBeforeShow()
	{
		UpdateData();
	}

	public void UpdateData()
	{
		if (ShowBuffList.Count > 0)
		{
			CurShowInfo = ShowBuffList[0];
			ShowBuffList.RemoveAt(0);
		}
		else
		{
			CurShowInfo = null;
		}
		if (CurShowInfo == null)
		{
			CloseMe();
			return;
		}
		TipCountDown = MoraleConfig.Instance.GetMoraleBuffShowTime();
		MoraleBuffData moraleBuffData = (MoraleModel.Instance.BuffMap.ContainsKey(CurShowInfo.BuffId) ? MoraleModel.Instance.BuffMap[CurShowInfo.BuffId] : null);
		if (moraleBuffData != null)
		{
			GetText(1).ShowTextNew(moraleBuffData.Config.BuffName);
			GetText(2).ShowTextNew(moraleBuffData.Config.BuffDescDetail);
			UpdateState();
		}
	}

	public void UpdateState()
	{
		switch (CurShowInfo.State)
		{
		case EMoraleBuffState.Active:
			SetStateActive();
			break;
		case EMoraleBuffState.TempActive:
			SetStateTempActive();
			break;
		case EMoraleBuffState.NotActive:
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
		int[] array = new int[2] { 9, 10 };
		foreach (int num in array)
		{
			GetItem(num).SetUIActive(num == index);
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

	[AsyncStateMachine(typeof(_003CShowNextBuff_003Ed__21))]
	private UniTask ShowNextBuff()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CShowNextBuff_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowNextBuff_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
