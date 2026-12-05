using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ArtemisQteRingSingleItem : UiPanelBase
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
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ArtemisQteRingSingleItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ArtemisQteRingSingleItem artemisQteRingSingleItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					artemisQteRingSingleItem.SequencePlayer = new LevelSequencePlayer(artemisQteRingSingleItem.RootItem);
					List<UniTask> list = new List<UniTask>();
					UUIItem item = artemisQteRingSingleItem.GetItem(1);
					artemisQteRingSingleItem.NormalItem = new ArtemisQteRingSingleAreaItem();
					list.Add(artemisQteRingSingleItem.NormalItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner()));
					UUIItem item2 = artemisQteRingSingleItem.GetItem(2);
					artemisQteRingSingleItem.MissItem = new ArtemisQteRingSingleAreaItem();
					list.Add(artemisQteRingSingleItem.MissItem.CreateThenShowByActorAsync(((UActorComponent)item2).GetOwner()));
					UUIItem item3 = artemisQteRingSingleItem.GetItem(3);
					artemisQteRingSingleItem.PerfectItem = new ArtemisQteRingSingleAreaItem();
					list.Add(artemisQteRingSingleItem.PerfectItem.CreateThenShowByActorAsync(((UActorComponent)item3).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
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

	private LevelSequencePlayer? SequencePlayer;

	private ArtemisQteRingSingleAreaItem? NormalItem;

	private ArtemisQteRingSingleAreaItem? MissItem;

	private ArtemisQteRingSingleAreaItem? PerfectItem;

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

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		SequencePlayer?.Clear();
		SequencePlayer = null;
	}

	public void SetRotation(float angle)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		FRotator val = Rotator.Create(0f, angle, 0f).ToUeRotator();
		ArtemisQteRingSingleAreaItem? normalItem = NormalItem;
		if (normalItem != null)
		{
			normalItem.GetRootItem().SetUIRelativeRotation(ref val);
		}
		ArtemisQteRingSingleAreaItem? missItem = MissItem;
		if (missItem != null)
		{
			missItem.GetRootItem().SetUIRelativeRotation(ref val);
		}
		ArtemisQteRingSingleAreaItem? perfectItem = PerfectItem;
		if (perfectItem != null)
		{
			perfectItem.GetRootItem().SetUIRelativeRotation(ref val);
		}
	}

	public void InitItem()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? rootItem = GetRootItem();
		if (rootItem != null)
		{
			FRotator val = Rotator.Create(0f, 0f, 0f).ToUeRotator();
			rootItem.SetUIRelativeRotation(ref val);
		}
		UUIItem? rootItem2 = GetRootItem();
		if (rootItem2 != null)
		{
			rootItem2.SetUIItemScale(new FVector(1f, 1f, 1f));
		}
		UUIItem? rootItem3 = GetRootItem();
		if (rootItem3 != null)
		{
			rootItem3.SetAlpha(1f);
		}
	}

	public void SetType(EArtemisAreaType type)
	{
		SetActive(visibility: true);
		NormalItem?.SetHighLight(type == EArtemisAreaType.PerfectArea);
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(type == EArtemisAreaType.BlankArea);
		}
		UUIItem? item2 = GetItem(1);
		if (item2 != null)
		{
			item2.SetAlpha(1f);
		}
		UUIItem? item3 = GetItem(2);
		if (item3 != null)
		{
			item3.SetAlpha(0f);
		}
		UUIItem? item4 = GetItem(3);
		if (item4 != null)
		{
			item4.SetAlpha(0f);
		}
	}

	public void SetFill(float amount)
	{
		NormalItem?.SetFillAmount(amount);
		MissItem?.SetFillAmount(amount);
		PerfectItem?.SetFillAmount(amount);
		NormalItem?.SetCustomMaterialScalarParameter(amount);
		MissItem?.SetCustomMaterialScalarParameter(amount);
		PerfectItem?.SetCustomMaterialScalarParameter(amount);
	}

	public void SetAlpha(float alpha)
	{
		UUIItem? rootItem = GetRootItem();
		if (rootItem != null)
		{
			rootItem.SetAlpha(alpha);
		}
	}

	public void PlayAnim(string sequenceName)
	{
		if (SequencePlayer.GetCurrentSequence() == sequenceName)
		{
			SequencePlayer.ReplaySequenceByKey(sequenceName);
			return;
		}
		SequencePlayer.StopPlayingSequence();
		SequencePlayer.PlayLevelSequenceByName(sequenceName);
	}

	public void PlayLevelSequenceByName(string sequenceName)
	{
		SequencePlayer.PlayLevelSequenceByName(sequenceName);
	}

	public void StopPlayingSequence(string sequenceName)
	{
		if (SequencePlayer.GetCurrentSequence() == sequenceName)
		{
			SequencePlayer.StopPlayingSequence();
		}
	}
}
