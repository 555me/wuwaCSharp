using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class DrinksQTEPanel : UiPanelBase
{
	private static class EItem
	{
		public const int BtnItem = 0;

		public const int ThreePartItem1 = 1;

		public const int ThreePartItem2 = 2;

		public const int ThreePartItem3 = 3;

		public const int TwoPartItem1 = 4;

		public const int TwoPartItem2 = 5;

		public const int Pointer = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DrinksQTEPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DrinksQTEPanel drinksQTEPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					drinksQTEPanel.Button = new DrinksQTEButton();
					drinksQTEPanel.Button.OnClickedCb = drinksQTEPanel.OnClickedCb;
					list.Add(drinksQTEPanel.Button.CreateThenShowByActorAsync(((UActorComponent)drinksQTEPanel.GetItem(0)).GetOwner()));
					drinksQTEPanel.ThreePart1 = new DrinksQTESectionItem();
					list.Add(drinksQTEPanel.ThreePart1.CreateThenShowByActorAsync(((UActorComponent)drinksQTEPanel.GetItem(1)).GetOwner()));
					drinksQTEPanel.ThreePart2 = new DrinksQTESectionItem();
					list.Add(drinksQTEPanel.ThreePart2.CreateThenShowByActorAsync(((UActorComponent)drinksQTEPanel.GetItem(2)).GetOwner()));
					drinksQTEPanel.ThreePart3 = new DrinksQTESectionItem();
					list.Add(drinksQTEPanel.ThreePart3.CreateThenShowByActorAsync(((UActorComponent)drinksQTEPanel.GetItem(3)).GetOwner()));
					drinksQTEPanel.ThreePartList = new List<DrinksQTESectionItem> { drinksQTEPanel.ThreePart1, drinksQTEPanel.ThreePart2, drinksQTEPanel.ThreePart3 };
					drinksQTEPanel.TwoPart1 = new DrinksQTESectionItem();
					list.Add(drinksQTEPanel.TwoPart1.CreateThenShowByActorAsync(((UActorComponent)drinksQTEPanel.GetItem(4)).GetOwner()));
					drinksQTEPanel.TwoPart2 = new DrinksQTESectionItem();
					list.Add(drinksQTEPanel.TwoPart2.CreateThenShowByActorAsync(((UActorComponent)drinksQTEPanel.GetItem(5)).GetOwner()));
					drinksQTEPanel.TwoPartList = new List<DrinksQTESectionItem> { drinksQTEPanel.TwoPart1, drinksQTEPanel.TwoPart2 };
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__16>(ref val2, ref this);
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

	protected float MaxTime = 9f;

	protected float CurTime;

	protected float Speed;

	protected Rotator CurRot = Rotator.Create(0f, 45f, 0f);

	protected DrinksQTEButton? Button;

	protected List<int> QTEList = new List<int>();

	protected List<DrinksQTESectionItem> ThreePartList = new List<DrinksQTESectionItem>();

	protected DrinksQTESectionItem ThreePart1;

	protected DrinksQTESectionItem ThreePart2;

	protected DrinksQTESectionItem ThreePart3;

	protected List<DrinksQTESectionItem> TwoPartList = new List<DrinksQTESectionItem>();

	protected DrinksQTESectionItem TwoPart1;

	protected DrinksQTESectionItem TwoPart2;

	protected bool IsFront = true;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__16))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		MaxTime = DrinksConfig.Instance.GetQTETimeLimit();
		Speed = DrinksConfig.Instance.GetQTESpeed();
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			FRotator val = CurRot.ToUeRotator();
			item.SetUIRelativeRotation(ref val);
		}
	}

	public void StartQTE()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		IsFront = true;
		DrinksPlayProxy proxy = DrinksModel.Instance.GetProxy();
		proxy.HideClose();
		proxy.SetNeedTick(value: true);
		CurRot.Yaw = 45f;
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			FRotator val = CurRot.ToUeRotator();
			item.SetUIRelativeRotation(ref val);
		}
		CurTime = 0f;
		Button?.SetSelfActive(isActive: true);
		DrinksModel instance = DrinksModel.Instance;
		EDrinksPlayStep curStep = instance.GetCurStep();
		DrinksResultInfo currentPlayData = instance.GetCurrentPlayData();
		int id = ((curStep == EDrinksPlayStep.Drink1) ? currentPlayData.DrinkBase[0] : currentPlayData.DrinkBase[1]);
		DrinksSoftDrinkData drinksByBaseId = instance.GetDrinksByBaseId(id);
		QTEList = new List<int>(drinksByBaseId.GetAllBaseId());
		InitSectionItem();
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIActive(true);
		}
		EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "MakeDrinkQTEShow");
	}

	protected void InitSectionItem()
	{
		ThreePart1.SetUiActive(QTEList.Count == 3);
		ThreePart2.SetUiActive(QTEList.Count == 3);
		ThreePart3.SetUiActive(QTEList.Count == 3);
		TwoPart1.SetUiActive(QTEList.Count == 2);
		TwoPart2.SetUiActive(QTEList.Count == 2);
		for (int i = 0; i < QTEList.Count; i++)
		{
			if (QTEList.Count == 3)
			{
				ThreePartList[i].ApplyDrinkData(QTEList[i]);
			}
			else
			{
				TwoPartList[i].ApplyDrinkData(QTEList[i]);
			}
		}
	}

	protected void UpdateSectionItem()
	{
		int endSection = GetEndSection();
		for (int i = 0; i < QTEList.Count; i++)
		{
			if (QTEList.Count == 3)
			{
				ThreePartList[i].SetIsSelected(i == endSection);
			}
			else
			{
				TwoPartList[i].SetIsSelected(i == endSection);
			}
		}
	}

	protected void OnProcessEnd()
	{
		int endSection = GetEndSection();
		DrinksModel.Instance?.OnDrinkBaseQTEEnd(QTEList[endSection]);
	}

	protected int GetEndSection()
	{
		float num = CurRot.Yaw + 45f;
		float num2 = 90f / (float)QTEList.Count;
		int num3 = (int)Math.Max(1.0, Math.Ceiling(num / num2));
		return QTEList.Count - num3;
	}

	public void OnTick(float deltaTime)
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		CurTime += deltaTime;
		float num = 90f / Speed * deltaTime;
		float num2 = CurRot.Yaw + num * (float)((!IsFront) ? 1 : (-1));
		if (IsFront && num2 <= -45f)
		{
			num2 = -45f;
			IsFront = false;
		}
		else if (!IsFront && num2 >= 45f)
		{
			num2 = 45f;
			IsFront = true;
		}
		CurRot.Yaw = num2;
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			FRotator val = CurRot.ToUeRotator();
			item.SetUIRelativeRotation(ref val);
		}
		Button.OnTick(1f - CurTime / MaxTime);
		if (CurTime >= MaxTime)
		{
			Button?.OnClickedBtn();
		}
	}

	private void OnClickedCb()
	{
		Button?.SetSelfActive(isActive: false);
		UpdateSectionItem();
		DrinksModel.Instance.GetProxy().SetNeedTick(value: false);
	}

	public void OnFadeSequenceEnd()
	{
		OnProcessEnd();
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIActive(false);
		}
	}
}
