using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.NewWorld.SceneItem;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.QuickHack;

public class QuickHackMarksItem : UiPanelBase
{
	private class EComponentType
	{
		public const int IconLayout = 0;

		public const int IconItem = 1;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CStartMarkAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuickHackMarkInstance mark;

		public QuickHackMarksItem _003C_003E4__this;

		private int _003CiconIndex_003E5__2;

		private QuickHackMarksIconItem _003CiconItem_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuickHackMarksItem quickHackMarksItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0155;
				}
				int id = mark.GetId();
				if (!quickHackMarksItem.ShowingMarkIdSet.Contains(id))
				{
					quickHackMarksItem.ShowingMarkIdSet.Add(id);
					_003CiconIndex_003E5__2 = -1;
					_003CiconItem_003E5__3 = null;
					if (quickHackMarksItem.IdleIndexQueue.Size > 0)
					{
						int index = (_003CiconIndex_003E5__2 = quickHackMarksItem.IdleIndexQueue.Pop());
						_003CiconItem_003E5__3 = quickHackMarksItem.IconList[index];
					}
					if (_003CiconItem_003E5__3 != null)
					{
						goto IL_015c;
					}
					AActor val2 = LguiUtil.Instance.DuplicateActor(((UActorComponent)quickHackMarksItem.GetItem(1)).GetOwner(), (USceneComponent?)(object)quickHackMarksItem.GetItem(0));
					if (val2 != null)
					{
						_003CiconItem_003E5__3 = new QuickHackMarksIconItem();
						_003CiconIndex_003E5__2 = quickHackMarksItem.IconList.Count;
						quickHackMarksItem.IconList.Add(_003CiconItem_003E5__3);
						UniTask val3 = _003CiconItem_003E5__3.CreateByActorAsync(val2);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStartMarkAsync_003Ed__15>(ref val, ref this);
							return;
						}
						goto IL_0155;
					}
					quickHackMarksItem.ShowingMarkIdSet.Remove(id);
				}
				goto end_IL_000e;
				IL_015c:
				_003CiconItem_003E5__3.SetActive(visibility: true);
				_003CiconItem_003E5__3.StartPerform(mark, quickHackMarksItem.OnFinishMark);
				quickHackMarksItem.ShowingIconIndices.Add(_003CiconIndex_003E5__2);
				int count = quickHackMarksItem.ShowingIconIndices.Count;
				if (count > 1)
				{
					for (int i = 0; i < count; i++)
					{
						quickHackMarksItem.IconList[quickHackMarksItem.ShowingIconIndices[i]].GetRootItem().SetHierarchyIndex(i);
					}
				}
				goto end_IL_000e;
				IL_0155:
				val.GetResult();
				goto IL_015c;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CiconItem_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CiconItem_003E5__3 = null;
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

	private const int HEAD_DEFAULT_OFFSET = 30;

	private EntityHandle? Owner;

	private Action<EntityHandle>? OnMarksFinish;

	private readonly List<QuickHackMarksIconItem> IconList = new List<QuickHackMarksIconItem>();

	private readonly List<int> ShowingIconIndices = new List<int>();

	private readonly HashSet<int> ShowingMarkIdSet = new HashSet<int>();

	private readonly Queue<int> IdleIndexQueue = new Queue<int>(4);

	private Nullable SocketName;

	private Vector? WorldLocationOffset;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		GetItem(1).SetUIActive(false);
	}

	protected override void OnBeforeDestroy()
	{
		Owner = null;
		OnMarksFinish = null;
		SocketName = null;
		WorldLocationOffset = null;
	}

	public void RegisterMarkOwner(EntityHandle owner, Action<EntityHandle> onMarksFinish)
	{
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		Owner = owner;
		OnMarksFinish = onMarksFinish;
		WorldEntity entity = owner.Entity;
		SceneItemQuickHackComponent component = ((Entity)entity).GetComponent<SceneItemQuickHackComponent>();
		if (component != null)
		{
			Vector hackIconOffset = component.GetHackIconOffset();
			if (hackIconOffset != null)
			{
				WorldLocationOffset = Vector.Create();
				WorldLocationOffset.DeepCopy(hackIconOffset);
			}
			return;
		}
		AActor val = ((Entity)entity).GetComponent<BaseActorComponent>()?.Owner;
		BaseInfoComponent? baseInfo = ((Entity)entity).GetComponent<CreatureDataComponent>().GetBaseInfo();
		IHeadStateViewConfig val2 = ((baseInfo != null) ? baseInfo.HeadStateViewConfig : null);
		if (val2 == null)
		{
			return;
		}
		WorldLocationOffset = Vector.Create();
		WorldLocationOffset.Z = val2.ZOffset + 30;
		if (val is TsBaseCharacter tsBaseCharacter)
		{
			string headStateSocketName = val2.HeadStateSocketName;
			Nullable socketName = ((headStateSocketName != null) ? FNameUtil.GetDynamicFName(headStateSocketName) : ((Nullable)null)) ?? FNameUtil.GetDynamicFName("MarkCase");
			USkeletalMeshComponent mesh = ((ACharacter)tsBaseCharacter).Mesh;
			if (mesh != null && ((USceneComponent)mesh).DoesSocketExist(socketName.Value))
			{
				SocketName = socketName;
			}
		}
	}

	public bool GetWorldLocation(Vector outVector)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		if (Owner == null || !Owner.Valid)
		{
			return false;
		}
		BaseActorComponent component = ((Entity)Owner.Entity).GetComponent<BaseActorComponent>();
		AActor val = component?.Owner;
		if (val == null)
		{
			return false;
		}
		bool flag = false;
		if (val is TsBaseCharacter tsBaseCharacter && SocketName.HasValue)
		{
			USkeletalMeshComponent mesh = ((ACharacter)tsBaseCharacter).Mesh;
			if (mesh != null)
			{
				FVectorDouble val2 = ((USceneComponent)mesh).D_GetSocketLocation(SocketName.Value);
				outVector.FromUeVector(ref val2);
				flag = true;
			}
		}
		if (!flag)
		{
			outVector.FromUeVector(component.ActorLocationProxy);
		}
		if (WorldLocationOffset != null)
		{
			outVector.AdditionEqual(WorldLocationOffset);
		}
		return true;
	}

	[AsyncStateMachine(typeof(_003CStartMarkAsync_003Ed__15))]
	public UniTask StartMarkAsync(QuickHackMarkInstance mark)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CStartMarkAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.mark = mark;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartMarkAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnFinishMark(int markId)
	{
		int count = ShowingIconIndices.Count;
		for (int i = 0; i < count; i++)
		{
			int num = ShowingIconIndices[i];
			QuickHackMarksIconItem quickHackMarksIconItem = IconList[num];
			if (quickHackMarksIconItem.GetMarkId() == markId)
			{
				quickHackMarksIconItem.SetActive(visibility: false);
				ShowingIconIndices.RemoveAt(i);
				ShowingMarkIdSet.Remove(markId);
				IdleIndexQueue.Push(num);
				break;
			}
		}
		if (ShowingIconIndices.Count <= 0 && OnMarksFinish != null && Owner != null)
		{
			OnMarksFinish(Owner);
		}
	}
}
