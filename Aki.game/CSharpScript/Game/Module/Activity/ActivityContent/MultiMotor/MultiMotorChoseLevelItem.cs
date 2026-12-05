using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MultiMotor;

public class MultiMotorChoseLevelItem : GridProxyAbstract<int>
{
	private class EItemComponents
	{
		public const int Toggle = 0;

		public const int TitleTexture = 1;

		public const int NumberSprite = 2;

		public const int FinishItem = 3;

		public const int LockItem = 4;

		public const int RedDotItem = 5;

		public const int RankSprite = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadTitleTextureAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MultiMotorChoseLevelItem _003C_003E4__this;

		public OnlineMotorLevel config;

		public UUIExtendToggleTextureTransition titleTexture;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MultiMotorChoseLevelItem multiMotorChoseLevelItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = multiMotorChoseLevelItem.SetExtendToggleTextureTransitionGroupByPath(config.LevelTitleTexture, titleTexture, new EToggleTransitionState[3]
					{
						default,
						(EToggleTransitionState)1,
						(EToggleTransitionState)2
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadTitleTextureAsync_003Ed__5>(ref val2, ref this);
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
				((ULGUIBehaviour)titleTexture).RootUIComp.Get().SetUIActive(true);
				string levelTitleTextureSelect = config.LevelTitleTextureSelect;
				UUIExtendToggleTextureTransition uiExtendToggleTextureTransition = titleTexture;
				EToggleTransitionState[] array = new EToggleTransitionState[3];
				RuntimeHelpers.InitializeArray(array, __ldtoken(_003CPrivateImplementationDetails_003E._2848698AA4B3431E3DB06C343CA2CB0455F8AAF16C85CDD828C92DDF7DC134F8));
				UniTaskExtensions.Forget(multiMotorChoseLevelItem.SetExtendToggleTextureTransitionGroupByPath(levelTitleTextureSelect, uiExtendToggleTextureTransition, array));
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

	public Action<int, UUIExtendToggle>? OnClickToggleCallBack;

	private int LevelId;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIExtendToggleTextureTransition));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		LevelId = data;
		Nullable motorMultiParkourLevelById = MultiMotorConfig.Instance.GetMotorMultiParkourLevelById(LevelId);
		if (!motorMultiParkourLevelById.HasValue)
		{
			return;
		}
		UUIExtendToggleTextureTransition uiExtendToggleTextureTransition = GetUiExtendToggleTextureTransition(1);
		((ULGUIBehaviour)uiExtendToggleTextureTransition).RootUIComp.Get().SetUIActive(false);
		UniTaskExtensions.Forget(LoadTitleTextureAsync(motorMultiParkourLevelById.Value, uiExtendToggleTextureTransition));
		OnlineMotorLevel value = motorMultiParkourLevelById.Value;
		SetSpriteByPath(value.LevelTitleSprite, GetSprite(2), setSize: false);
		bool levelUnLock = MultiMotorModel.Instance.GetLevelUnLock(LevelId);
		GetItem(4).SetUIActive(!levelUnLock);
		if (!levelUnLock)
		{
			GetItem(3).SetUIActive(false);
			((UUIItem)GetSprite(6)).SetUIActive(false);
			GetItem(5).SetUIActive(false);
			return;
		}
		MultiMotorLevelData value2 = null;
		MultiMotorModel.Instance.ActivityData?.LevelDataMap.TryGetValue(LevelId, out value2);
		bool uIActive = value2?.IsFinish ?? false;
		GetItem(3).SetUIActive(uIActive);
		GetItem(5).SetUIActive(value2?.HasLevelRedDot ?? false);
		int num = value2?.BestRanking ?? 0;
		if (num > 0)
		{
			MultiMotorDefine.MultiMotorRankSprite.TryGetValue(num, out string value3);
			string resourcePath = UiResourceConfig.Instance.GetResourcePath(value3);
			SetSpriteByPath(resourcePath, GetSprite(6), setSize: false);
		}
		((UUIItem)GetSprite(6)).SetUIActive(num > 0);
	}

	[AsyncStateMachine(typeof(_003CLoadTitleTextureAsync_003Ed__5))]
	private UniTask LoadTitleTextureAsync(OnlineMotorLevel config, UUIExtendToggleTextureTransition titleTexture)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadTitleTextureAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.config = config;
		obj.titleTexture = titleTexture;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadTitleTextureAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickToggle(EToggleState _)
	{
		MultiMotorLevelData value = null;
		MultiMotorModel.Instance.ActivityData?.LevelDataMap.TryGetValue(LevelId, out value);
		if (value != null && value.HasLevelRedDot)
		{
			value.ReadLevelRedDot();
			GetItem(5).SetUIActive(false);
		}
		OnClickToggleCallBack?.Invoke(LevelId, GetExtendToggle(0));
	}

	public void SelectToggle()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)1, true, false, false);
	}
}
