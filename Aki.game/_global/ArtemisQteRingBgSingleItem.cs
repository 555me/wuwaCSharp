using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ArtemisQteRingBgSingleItem : UiPanelBase
{
	private class EComponents
	{
		public const int PanelCircleTop = 0;

		public const int PanelAreaNormal = 1;

		public const int PanelAreaMiss = 2;

		public const int PanelAreaPerfect = 3;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ArtemisQteRingBgSingleItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ArtemisQteRingBgSingleItem artemisQteRingBgSingleItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					UUIItem item = artemisQteRingBgSingleItem.GetItem(1);
					item.SetAlpha(1f);
					artemisQteRingBgSingleItem.NormalItem = new ArtemisQteRingSingleAreaItem();
					list.Add(artemisQteRingBgSingleItem.NormalItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner()));
					UUIItem item2 = artemisQteRingBgSingleItem.GetItem(2);
					item2.SetAlpha(1f);
					artemisQteRingBgSingleItem.MissItem = new ArtemisQteRingSingleAreaItem();
					list.Add(artemisQteRingBgSingleItem.MissItem.CreateThenShowByActorAsync(((UActorComponent)item2).GetOwner()));
					UUIItem item3 = artemisQteRingBgSingleItem.GetItem(3);
					item3.SetAlpha(1f);
					artemisQteRingBgSingleItem.PerfectItem = new ArtemisQteRingSingleAreaItem();
					list.Add(artemisQteRingBgSingleItem.PerfectItem.CreateThenShowByActorAsync(((UActorComponent)item3).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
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

	protected int StartIndex;

	protected int EndIndex;

	protected bool IsWholeRing;

	private ArtemisQteRingSingleAreaItem? NormalItem;

	private ArtemisQteRingSingleAreaItem? MissItem;

	private ArtemisQteRingSingleAreaItem? PerfectItem;

	public ArtemisQteRingBgSingleItem(int startIndex, int endIndex, bool isWholeRing)
	{
		StartIndex = startIndex;
		EndIndex = endIndex;
		IsWholeRing = isWholeRing;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		Init();
	}

	private void Init()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(1);
		UUIItem? item2 = GetItem(2);
		int num = Math.Max(StartIndex - 1, 0) * 10;
		FRotator val = Rotator.Create(0f, (float)(-num), 0f).ToUeRotator();
		item.SetUIRelativeRotation(ref val);
		item2.SetUIRelativeRotation(ref val);
		float fillAmount = (float)ArtemisQteDefine.CalculateCellSize(StartIndex, EndIndex) / 36f;
		NormalItem.SetFillAmount(fillAmount);
		MissItem.SetFillAmount(fillAmount);
	}

	public void SetType(EArtemisAreaType type)
	{
		switch (type)
		{
		case EArtemisAreaType.BlankArea:
			GetItem(1).SetUIActive(false);
			GetItem(3).SetUIActive(false);
			GetItem(2).SetUIActive(false);
			GetItem(0).SetUIActive(true);
			break;
		case EArtemisAreaType.QteArea:
		case EArtemisAreaType.PerfectArea:
			break;
		}
	}
}
