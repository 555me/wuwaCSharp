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

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolScheduleBehaviorItem : GridProxyAbstract<SolarSchoolScheduleBehaviorData>
{
	private class EComponents
	{
		public const int Root = 0;

		public const int TxtBg = 1;

		public const int TexIcon = 2;

		public const int TxtContent = 3;

		public const int PnlStarList = 4;

		public const int SprStar01 = 5;

		public const int BtnAdd = 6;

		public const int SprFrameCur = 7;

		public const int ItemNormalDes = 8;

		public const int RecommendItem = 9;

		public const int PnlLevel = 10;

		public const int TxtLevel = 11;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshBg_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolScheduleBehaviorItem _003C_003E4__this;

		public SolarSchoolScheduleBehaviorData data;

		private UUIExtendToggleTextureTransition _003Ctransition_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolScheduleBehaviorItem solarSchoolScheduleBehaviorItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00bd;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_014c;
				}
				_003Ctransition_003E5__2 = solarSchoolScheduleBehaviorItem.GetUiExtendToggleTextureTransition(1);
				UniTask val2;
				if (_003Ctransition_003E5__2 != null)
				{
					if (!string.IsNullOrEmpty(data.BgNmlPath))
					{
						val2 = solarSchoolScheduleBehaviorItem.SetExtendToggleTextureTransitionGroupByPath(data.BgNmlPath, _003Ctransition_003E5__2, new EToggleTransitionState[3]
						{
							default,
							(EToggleTransitionState)1,
							(EToggleTransitionState)2
						});
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshBg_003Ed__19>(ref val, ref this);
							return;
						}
						goto IL_00bd;
					}
					goto IL_00c4;
				}
				goto end_IL_000e;
				IL_00c4:
				if (!string.IsNullOrEmpty(data.BgHoldPath))
				{
					string bgHoldPath = data.BgHoldPath;
					UUIExtendToggleTextureTransition uiExtendToggleTextureTransition = _003Ctransition_003E5__2;
					EToggleTransitionState[] array = new EToggleTransitionState[3];
					RuntimeHelpers.InitializeArray(array, __ldtoken(_003CPrivateImplementationDetails_003E._2848698AA4B3431E3DB06C343CA2CB0455F8AAF16C85CDD828C92DDF7DC134F8));
					val2 = solarSchoolScheduleBehaviorItem.SetExtendToggleTextureTransitionGroupByPath(bgHoldPath, uiExtendToggleTextureTransition, array);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshBg_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_014c;
				}
				goto end_IL_000e;
				IL_014c:
				val.GetResult();
				goto end_IL_000e;
				IL_00bd:
				val.GetResult();
				goto IL_00c4;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ctransition_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ctransition_003E5__2 = null;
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

	private SolarSchoolScheduleBehaviorData? Data;

	private GenericLayout<SolarSchoolStarItem, bool>? StarLayout;

	public Action<SolarSchoolScheduleBehaviorData>? SelectCallback { get; set; }

	public Action<SolarSchoolScheduleBehaviorData>? AddCallback { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIExtendToggleTextureTransition));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickToggle));
		num++;
		span2[num] = (6, new Action(OnClickAdd));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		CreateStarLayout();
		UUIButtonComponent? button = GetButton(6);
		if (button != null)
		{
			((UUISelectableComponent)button).SetCanClickWhenDisable(true);
		}
	}

	public override void Refresh(SolarSchoolScheduleBehaviorData data, bool isSelected, int gridIndex)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		UUIText? text = GetText(3);
		if (text != null)
		{
			text.SetText(data.Name, true);
		}
		RefreshLevel(data);
		if (!string.IsNullOrEmpty(data.IconPath))
		{
			SetTextureByPath(data.IconPath, GetTexture(2));
		}
		RefreshStars(data.StarLevel);
		UniTaskExtensions.Forget(RefreshBg(data));
		SetAddEnabled(data.IsAddEnabled);
		SetSelectedState(isSelected);
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			Nullable currentLevelRow = SolarSchoolGamePlayModel.Instance.PlayerData.GetCurrentLevelRow(data.BehaviorId);
			int uIActive;
			if (!currentLevelRow.HasValue)
			{
				uIActive = 0;
			}
			else
			{
				SolarSchoolBehavior valueOrDefault = currentLevelRow.GetValueOrDefault();
				uIActive = (valueOrDefault.IsRecommend ? 1 : 0);
			}
			item.SetUIActive((byte)uIActive != 0);
		}
	}

	public void SetAddEnabled(bool enabled)
	{
		UUIButtonComponent? button = GetButton(6);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(enabled);
		}
	}

	public override void Clear()
	{
		Data = null;
	}

	public UUIItem? GetGuideBehaviorItem()
	{
		UUIButtonComponent? button = GetButton(6);
		if (button == null)
		{
			return null;
		}
		return ((ULGUIBehaviour)button).GetRootComponent();
	}

	public override void OnSelected(bool fireEvent)
	{
		SetSelectedState(selected: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelectedState(selected: false);
	}

	[AsyncStateMachine(typeof(_003CRefreshBg_003Ed__19))]
	private UniTask RefreshBg(SolarSchoolScheduleBehaviorData data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshBg_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshBg_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CreateStarLayout()
	{
		UUIHorizontalLayout horizontalLayout = GetHorizontalLayout(4);
		UUISprite? sprite = GetSprite(5);
		AActor obj = ((sprite != null) ? ((UActorComponent)sprite).GetOwner() : null);
		AUIBaseActor val = (AUIBaseActor)(object)((obj is AUIBaseActor) ? obj : null);
		if (horizontalLayout != null && val != null)
		{
			StarLayout = new GenericLayout<SolarSchoolStarItem, bool>((UUILayoutBase)(object)horizontalLayout, () => new SolarSchoolStarItem(), val);
		}
	}

	private void RefreshStars(int starLevel)
	{
		bool flag = starLevel > 0;
		StarLayout?.SetActive(flag);
		UUIItem? item = GetItem(8);
		if (item != null)
		{
			item.SetUIActive(!flag);
		}
		if (flag)
		{
			bool[] array = new bool[starLevel];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = true;
			}
			StarLayout?.RefreshByData(array);
		}
	}

	private void RefreshLevel(SolarSchoolScheduleBehaviorData data)
	{
		bool flag = data.BehaviorType != ESolarSchoolBehaviorType.Special && data.Level > 0;
		UUIItem? item = GetItem(10);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		if (flag)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(11), "SolarSchool_Schedule_BehaviorLv", new _003C_003Ez__ReadOnlySingleElementList<object>(data.Level));
		}
	}

	private void SetSelectedState(bool selected)
	{
		UUISprite? sprite = GetSprite(7);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(selected);
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(selected ? 1 : 0), false, false, false);
		}
	}

	private void OnClickToggle(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1 && Data != null)
		{
			ScrollViewDelegate?.SelectGridProxy(GridIndex, DisplayIndex, fireEvent: false);
			SelectCallback?.Invoke(Data);
		}
	}

	private void OnClickAdd()
	{
		if (Data != null)
		{
			ScrollViewDelegate?.SelectGridProxy(GridIndex, DisplayIndex, fireEvent: false);
			SelectCallback?.Invoke(Data);
			AddCallback?.Invoke(Data);
		}
	}
}
