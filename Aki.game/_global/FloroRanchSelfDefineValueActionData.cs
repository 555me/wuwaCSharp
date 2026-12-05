using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

public class FloroRanchSelfDefineValueActionData : FloroRanchActionDataBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnExecute_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchSelfDefineValueActionData _003C_003E4__this;

		private void MoveNext()
		{
			FloroRanchSelfDefineValueActionData floroRanchSelfDefineValueActionData = _003C_003E4__this;
			try
			{
				FloroRanchEntityBase entity = FloroRanchGamePlayModel.Instance.GetEntity(floroRanchSelfDefineValueActionData.ActionData.UnitIncId);
				if (entity == null)
				{
					Log.Instance.Error((ELogModule)246, (ELogAuthor)79, "FloroRanchSelfDefineValueActionData OnExecute 实体不存在", new ReadOnlySpan<(string, object)>(("UnitIncId", (object)floroRanchSelfDefineValueActionData.ActionData.UnitIncId)));
				}
				else
				{
					FloroRanchEntityDataComponent? floroRanchEntityDataComponent = entity.CheckGetComponent<FloroRanchEntityDataComponent>();
					int n = (int)MathUtils.Instance.LongToBigInt(floroRanchSelfDefineValueActionData.ActionData.N);
					int m = (int)MathUtils.Instance.LongToBigInt(floroRanchSelfDefineValueActionData.ActionData.M);
					int p = (int)MathUtils.Instance.LongToBigInt(floroRanchSelfDefineValueActionData.ActionData.P);
					floroRanchEntityDataComponent.TagData.SetDynamicParams(n, m, p);
					FloroRanchDebugLogUtil.LogSelfDefineValueActionInfo(entity, n, m, p);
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

	private readonly FRActionSelfDefineValue ActionData;

	public FloroRanchSelfDefineValueActionData(FloroRanchUnitActionMsg actionData)
		: base(actionData)
	{
		ActionData = actionData.SelfDefineValue;
	}

	[AsyncStateMachine(typeof(_003COnExecute_003Ed__2))]
	public override UniTask OnExecute()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnExecute_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnExecute_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
