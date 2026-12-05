using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class HotKeyTypeCreator
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateHotKeyType_003Ed__0 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<HotKeyTypeBase> _003C_003Et__builder;

		public int typeId;

		public bool isMultiKeyItem;

		public AActor actor;

		private NormalHotKeyType _003Ccomponent_003E5__2;

		private Awaiter _003C_003Eu__1;

		private MultiHotKeyType _003Ccomponent_003E5__3;

		private void MoveNext()
		{
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HotKeyTypeBase result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b6;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0192;
				}
				UniTask val2;
				if (typeId < 10000)
				{
					_003Ccomponent_003E5__2 = new NormalHotKeyType();
					_003Ccomponent_003E5__2.SetIsMultiKeyItem(isMultiKeyItem);
					val2 = _003Ccomponent_003E5__2.CreateThenShowByActorAsync(actor, new int[1] { typeId });
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateHotKeyType_003Ed__0>(ref val, ref this);
						return;
					}
					goto IL_00b6;
				}
				Nullable hotKeyTypeConfig = UiNavigationConfig.Instance.GetHotKeyTypeConfig(typeId);
				if (!hotKeyTypeConfig.HasValue)
				{
					result = null;
				}
				else
				{
					HotKeyType value = hotKeyTypeConfig.Value;
					if (value.Type == 0)
					{
						_003Ccomponent_003E5__3 = new MultiHotKeyType();
						_003Ccomponent_003E5__3.SetIsMultiKeyItem(isMultiKeyItem);
						MultiHotKeyType multiHotKeyType = _003Ccomponent_003E5__3;
						AActor val3 = actor;
						value = hotKeyTypeConfig.Value;
						val2 = multiHotKeyType.CreateThenShowByActorAsync(val3, value.GetHotKeyListArray());
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateHotKeyType_003Ed__0>(ref val, ref this);
							return;
						}
						goto IL_0192;
					}
					Log.Instance.Error((ELogModule)149, (ELogAuthor)10, "快捷键类型不存在!代码未进行注册", new ReadOnlySpan<(string, object)>(("Type", (object)typeId)));
					result = null;
				}
				goto end_IL_0007;
				IL_00b6:
				val.GetResult();
				result = _003Ccomponent_003E5__2;
				goto end_IL_0007;
				IL_0192:
				val.GetResult();
				result = _003Ccomponent_003E5__3;
				end_IL_0007:;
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

	[AsyncStateMachine(typeof(_003CCreateHotKeyType_003Ed__0))]
	public static UniTask<HotKeyTypeBase?> CreateHotKeyType(AActor actor, int typeId, bool isMultiKeyItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateHotKeyType_003Ed__0 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<HotKeyTypeBase>.Create();
		obj.actor = actor;
		obj.typeId = typeId;
		obj.isMultiKeyItem = isMultiKeyItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateHotKeyType_003Ed__0>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
