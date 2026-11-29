using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Module.HonamiStory.Data;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class HonamiStoryWeaponSuitInfoItem : GridProxyAbstract<IHonamiStoryWeaponSuitData>
{
	private enum EHonamiStoryWeaponSuitInfoItemComponent
	{
		TitleText,
		DescText,
		ActiveSprite,
		NonActiveSprite,
		TipSprite,
		SuitActiveItem,
		SuitNumText
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryWeaponSuitInfoItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryWeaponSuitInfoItem honamiStoryWeaponSuitInfoItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					honamiStoryWeaponSuitInfoItem.SuitActiveItem = new HonamiStoryWeaponSuitActiveItem();
					UniTask val = honamiStoryWeaponSuitInfoItem.SuitActiveItem.CreateThenShowByActorAsync(((UActorComponent)honamiStoryWeaponSuitInfoItem.GetItem(5)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val2, ref this);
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

	private HonamiStoryWeaponSuitActiveItem SuitActiveItem;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		TermExplanationRegistryParam param = new TermExplanationRegistryParam
		{
			UiText = GetText(1),
			ViewType = ETermExplanationViewType.Center,
			ReportType = ETermExplanationReportType.HonamiStory
		};
		TermExplanationController.Instance.RegisterTextHyperlinkByParam(param);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__4))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void Refresh(IHonamiStoryWeaponSuitData data, bool isSelected, int gridIndex)
	{
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		int suitId = data.SuitId;
		HonamiStoryWeaponSuitActiveData honamiStoryWeaponSuitActiveData = data.EquipData?.IsSuitActivate(suitId);
		CSharpScript.Game.Module.HonamiStory.Data.HonamiStoryWeaponSuitData weaponSuitData = HonamiStoryModel.Instance.GetWeaponSuitData(suitId);
		bool flag = honamiStoryWeaponSuitActiveData?.IsActive ?? false;
		UUIText text = GetText(6);
		text.SetText($"({honamiStoryWeaponSuitActiveData?.CurCount}/{honamiStoryWeaponSuitActiveData?.NeedCount})", true);
		bool flag2 = flag;
		Nullable val = ((UUIItem)text).changeColor;
		((UUIItem)text).SetChangeColor(flag2, ref val);
		UUIText text2 = GetText(0);
		LguiUtil.Instance.SetLocalTextNew(text2, weaponSuitData.Name);
		bool flag3 = flag;
		val = ((UUIItem)text2).changeColor;
		((UUIItem)text2).SetChangeColor(flag3, ref val);
		bool skillDescMode = HonamiStoryModel.Instance.GetSkillDescMode();
		string textStringId = (skillDescMode ? weaponSuitData.DescSimple : weaponSuitData.Desc);
		string[] args = (skillDescMode ? weaponSuitData.ArgsSimple : weaponSuitData.Args);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), textStringId, args);
		UUIText text3 = GetText(1);
		bool flag4 = flag;
		val = ((UUIItem)text3).changeColor;
		((UUIItem)text3).SetChangeColor(flag4, ref val);
		((UUIItem)GetSprite(2)).SetUIActive(flag);
		((UUIItem)GetSprite(3)).SetUIActive(!flag);
		((UUIItem)GetSprite(4)).SetUIActive(false);
		SuitActiveItem.Refresh(data);
	}
}
