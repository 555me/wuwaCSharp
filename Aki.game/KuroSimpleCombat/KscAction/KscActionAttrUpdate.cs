using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.KuroSimpleCombat;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf.Collections;
using UnrealEngine;

namespace KuroSimpleCombat.KscAction;

public class KscActionAttrUpdate : KscActionBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRunContent_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KscActionAttrUpdate _003C_003E4__this;

		private object _003C_003E7__wrap1;

		private int _003C_003E7__wrap2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0343: Unknown result type (might be due to invalid IL or missing references)
			//IL_0348: Unknown result type (might be due to invalid IL or missing references)
			//IL_0350: Unknown result type (might be due to invalid IL or missing references)
			//IL_0305: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_030a: Unknown result type (might be due to invalid IL or missing references)
			//IL_030e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0313: Unknown result type (might be due to invalid IL or missing references)
			//IL_0328: Unknown result type (might be due to invalid IL or missing references)
			//IL_032a: Unknown result type (might be due to invalid IL or missing references)
			//IL_026b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0270: Unknown result type (might be due to invalid IL or missing references)
			//IL_0274: Unknown result type (might be due to invalid IL or missing references)
			//IL_027b: Expected I4, but got Unknown
			//IL_027f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KscActionAttrUpdate kscActionAttrUpdate = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					_003C_003E7__wrap1 = null;
					_003C_003E7__wrap2 = 0;
					try
					{
						if (kscActionAttrUpdate.IsCancel)
						{
							goto IL_02d9;
						}
						KscSubModelBase curSubModel = kscActionAttrUpdate.KscCtrl.CurSubModel;
						int valueOrDefault = (curSubModel?.GetLogicProxy(kscActionAttrUpdate.EntityId)).GetValueOrDefault();
						if (valueOrDefault == 0)
						{
							kscActionAttrUpdate.Warn(KscLog.EModule.Attr, "实体属性更新时找不到实体", ("creatureId", (object)kscActionAttrUpdate.EntityId));
							goto IL_02d9;
						}
						if (!curSubModel.KscEntities.TryGetValue(valueOrDefault, out KscEntityHandle value) || !value.Valid)
						{
							kscActionAttrUpdate.Warn(KscLog.EModule.Attr, "实体属性更新时实体无效", ("kscEntityId", (object)valueOrDefault));
							goto IL_02d9;
						}
						SimpleCombatEntityAttributePbInfo attributePbInfo = kscActionAttrUpdate.Data.AttributePbInfo;
						if (attributePbInfo == null)
						{
							kscActionAttrUpdate.Warn(KscLog.EModule.Attr, "实体属性更新时 AttributePbInfo 为空", ("kscEntityId", (object)valueOrDefault));
							goto IL_02d9;
						}
						AKSC_Entity? kscEntity = value.KscEntity;
						UKSC_SkillComp obj = ((kscEntity != null) ? kscEntity.GetSkillComp() : null);
						UKSC_AttrSet val = ((obj != null) ? obj.AttrSet_ : null);
						if (val == null)
						{
							kscActionAttrUpdate.Warn(KscLog.EModule.Attr, "实体属性更新时 AttrSet 为空", ("kscEntityId", (object)valueOrDefault));
							goto IL_02d9;
						}
						Dictionary<int, int> dictionary = new Dictionary<int, int>();
						IEnumerator<KeyValuePair<int, int>> enumerator;
						if (attributePbInfo.AttributeMap != null)
						{
							enumerator = attributePbInfo.AttributeMap.GetEnumerator();
							try
							{
								while (enumerator.MoveNext())
								{
									KeyValuePair<int, int> current = enumerator.Current;
									dictionary[current.Key] = current.Value;
								}
							}
							finally
							{
								if (num < 0)
								{
									enumerator?.Dispose();
								}
							}
						}
						value.ApplyAttrDelta(dictionary);
						MapField<int, int> lockedAttributeMap = attributePbInfo.LockedAttributeMap;
						TMap<EKSC_AttrType, int> lockedAttrValues_ = val.LockedAttrValues_;
						int num2 = lockedAttributeMap?.Count ?? 0;
						int num3 = lockedAttrValues_?.Num() ?? 0;
						if (num2 == 0 && num3 == 0)
						{
							goto IL_02d9;
						}
						if (num2 == 0)
						{
							val.ClearAllLockedAttrValues();
							goto IL_02d9;
						}
						HashSet<int> hashSet = new HashSet<int>();
						enumerator = lockedAttributeMap.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								hashSet.Add(enumerator.Current.Key);
							}
						}
						finally
						{
							if (num < 0)
							{
								enumerator?.Dispose();
							}
						}
						if (lockedAttrValues_ != null && num3 > 0)
						{
							for (int i = 0; i < num3; i++)
							{
								EKSC_AttrType key = lockedAttrValues_.GetKey(i);
								if (!hashSet.Contains((int)key))
								{
									val.UnlockAttrValue(key);
								}
							}
						}
						enumerator = lockedAttributeMap.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								KeyValuePair<int, int> current2 = enumerator.Current;
								val.LockAttrValue((EKSC_AttrType)(byte)current2.Key, current2.Value);
							}
						}
						finally
						{
							if (num < 0)
							{
								enumerator?.Dispose();
							}
						}
						goto end_IL_0022;
						IL_02d9:
						_003C_003E7__wrap2 = 1;
						end_IL_0022:;
					}
					catch (object obj2)
					{
						_003C_003E7__wrap1 = obj2;
					}
					kscActionAttrUpdate.SetResult();
					UniTaskCompletionSource? promiseInternal = kscActionAttrUpdate.PromiseInternal;
					UniTask val2 = ((promiseInternal != null) ? promiseInternal.Task : UniTask.CompletedTask);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunContent_003Ed__2>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
				object obj3 = _003C_003E7__wrap1;
				if (obj3 != null)
				{
					ExceptionDispatchInfo.Capture((obj3 as Exception) ?? throw obj3).Throw();
				}
				int num4 = _003C_003E7__wrap2;
				if (num4 != 1)
				{
					_003C_003E7__wrap1 = null;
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

	public SimpleCombatEntityAttributeUpdateNotify Data;

	public KscActionAttrUpdate(long creatureId, SimpleCombatEntityAttributeUpdateNotify data)
		: base(creatureId)
	{
		Data = data;
	}

	[AsyncStateMachine(typeof(_003CRunContent_003Ed__2))]
	protected override UniTask RunContent()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRunContent_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRunContent_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
