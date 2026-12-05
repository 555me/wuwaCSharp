using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class VisionAssembleScrollItem : GridProxyAbstract<VisionAssembleScrollItemData>
{
	private enum EComponent
	{
		EmptyItem,
		EmptyItemText,
		VisionAssembleItem1,
		VisionAssembleItem2,
		VisionAssembleItem3,
		VisionAssembleItem4,
		VisionAssembleItem5,
		NumText,
		NameText,
		Toggle
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitItem_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public VisionAssembleScrollItem _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionAssembleScrollItem visionAssembleScrollItem = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0080;
				}
				Awaiter val3;
				if (num != 1)
				{
					if (visionAssembleScrollItem.InitCustomPromise != null)
					{
						val = visionAssembleScrollItem.InitCustomPromise.Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CInitItem_003Ed__6>(ref val, ref this);
							return;
						}
						goto IL_0080;
					}
					visionAssembleScrollItem.InitCustomPromise = new CustomPromise<bool>();
					List<UniTask> list = new List<UniTask>();
					for (int i = 0; i < 5; i++)
					{
						VisionAssembleItem visionAssembleItem = new VisionAssembleItem();
						visionAssembleScrollItem.AssembleItemList.Add(visionAssembleItem);
						list.Add(visionAssembleItem.CreateByActorAsync(((UActorComponent)visionAssembleScrollItem.GetItem(2 + i)).GetOwner()));
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitItem_003Ed__6>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
				visionAssembleScrollItem.InitCustomPromise.SetResult(true);
				result = true;
				goto end_IL_000e;
				IL_0080:
				val.GetResult();
				result = true;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshAssembleItem_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionAssembleScrollItem _003C_003E4__this;

		public VisionAssembleScrollItemData data;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionAssembleScrollItem visionAssembleScrollItem = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = visionAssembleScrollItem.InitItem().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRefreshAssembleItem_003Ed__10>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				List<VisionAssembleItem>.Enumerator enumerator = visionAssembleScrollItem.AssembleItemList.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						VisionAssembleItem current = enumerator.Current;
						current.SetActive(visibility: true);
						current.Reset();
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				VisionEquipGroupData visionEquipGroupData = data.VisionEquipGroupData;
				if (visionEquipGroupData != null)
				{
					int[] visionUniqueIdList = visionEquipGroupData.GetVisionUniqueIdList();
					int num2 = visionUniqueIdList.Length;
					for (int i = 0; i < num2; i++)
					{
						if (PhantomBattleModel.Instance.GetPhantomBattleData(visionUniqueIdList[i]) != null)
						{
							visionAssembleScrollItem.AssembleItemList[i].Update(visionUniqueIdList[i]);
						}
					}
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

	private readonly List<VisionAssembleItem> AssembleItemList = new List<VisionAssembleItem>();

	private VisionAssembleScrollItemData? CurrentData;

	private CustomPromise<bool>? InitCustomPromise;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIText)),
			(8, typeof(UUIText)),
			(9, typeof(UUIExtendToggle))
		};
		BtnBindInfo = new List<(int, Delegate)> { (9, new Action<EToggleState>(OnClickToggle)) };
	}

	private bool CanToggleExecuteChange()
	{
		if (!CurrentData.CurrentSelectState)
		{
			return CurrentData.CheckIfCanSelect();
		}
		return false;
	}

	[AsyncStateMachine(typeof(_003CInitItem_003Ed__6))]
	private UniTask<bool> InitItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitItem_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitItem_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickToggle(EToggleState toggleState)
	{
		if (CurrentData != null)
		{
			CurrentData.ClickCallback(CurrentData.VisionEquipGroupData);
		}
	}

	public override void Refresh(VisionAssembleScrollItemData data, bool isSelected, int gridIndex)
	{
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		((FScriptDelegate)GetExtendToggle(9).CanExecuteChange).Unbind();
		CurrentData = data;
		VisionEquipGroupData visionEquipGroupData = data.VisionEquipGroupData;
		string text = ((visionEquipGroupData != null) ? (visionEquipGroupData.GetIndex() + 1).ToString() : (gridIndex + 1).ToString());
		if (text.Length < 2)
		{
			text = "0" + text;
		}
		if (visionEquipGroupData == null)
		{
			GetItem(0).SetUIActive(true);
			((ULGUIBehaviour)GetExtendToggle(9)).RootUIComp.Get().SetUIActive(false);
			GetText(1).SetText(text, true);
			return;
		}
		GetItem(0).SetUIActive(false);
		((ULGUIBehaviour)GetExtendToggle(9)).RootUIComp.Get().SetUIActive(true);
		GetText(7).SetText(text, true);
		string name = visionEquipGroupData.GetName();
		GetText(8).SetText(name, true);
		EToggleState val = (EToggleState)(data.CurrentSelectState ? 1 : 0);
		GetExtendToggle(9).SetToggleState(val, false, false, false);
		GetExtendToggle(9).CanExecuteChange.Bind((Func<bool>)CanToggleExecuteChange);
		RefreshAssembleItem(data);
	}

	public override void Clear()
	{
		ResetToUnCheckedWithAnimSkipped();
	}

	[AsyncStateMachine(typeof(_003CRefreshAssembleItem_003Ed__10))]
	private UniTask RefreshAssembleItem(VisionAssembleScrollItemData data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAssembleItem_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAssembleItem_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ResetToUnCheckedWithAnimSkipped()
	{
		UUIExtendToggle extendToggle = GetExtendToggle(9);
		extendToggle.SetToggleStateForce((EToggleState)0, false, false, false);
		FToggleAnimationPlayInfo val = extendToggle.StateSwitchAnimations.Get((EToggleStateSwitch)1);
		if (!((UnrealScriptStructProxy)(object)val == (UnrealScriptStructProxy)null))
		{
			FSoftObjectPath levelSequence = val.Animation.LevelSequence;
			AActor owner = ((UActorComponent)extendToggle).GetOwner();
			((AUIBaseActor)((owner is AUIBaseActor) ? owner : null)).SequenceJumpToEnd(ref levelSequence);
		}
	}
}
