using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

public class RouletteGridStunt : RouletteGridBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__0 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RouletteGridStunt _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RouletteGridStunt rouletteGridStunt = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f6;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_017d;
				}
				rouletteGridStunt.IsIconTexture = false;
				if (rouletteGridStunt.Data != null)
				{
					rouletteGridStunt.Data.ShowNum = false;
					if (rouletteGridStunt.IsDataValid())
					{
						Nullable unlockedFreeStuntConfig = MechaSystemModel.Instance.GetUnlockedFreeStuntConfig(rouletteGridStunt.Data.Id);
						UniTask val2;
						if (unlockedFreeStuntConfig.HasValue)
						{
							ExploreTools valueOrDefault = unlockedFreeStuntConfig.GetValueOrDefault();
							rouletteGridStunt.Data.Name = valueOrDefault.Name;
							rouletteGridStunt.Data.UseType = (EGridUseType)valueOrDefault.UseType;
							val2 = rouletteGridStunt.LoadSpriteIcon(valueOrDefault.Icon);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__0>(ref val, ref this);
								return;
							}
							goto IL_00f6;
						}
						rouletteGridStunt.Data.Name = "Fishing_SkillUnlock";
						string resourcePath = UiResourceConfig.Instance.GetResourcePath("SP_RouletteGridLock");
						val2 = rouletteGridStunt.LoadSpriteIcon(resourcePath);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__0>(ref val, ref this);
							return;
						}
						goto IL_017d;
					}
				}
				goto end_IL_000e;
				IL_00f6:
				val.GetResult();
				goto end_IL_000e;
				IL_017d:
				val.GetResult();
				end_IL_000e:;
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

	[AsyncStateMachine(typeof(_003CInit_003Ed__0))]
	protected override UniTask Init()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__0 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__0>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnSelect(bool bSelect)
	{
		if (bSelect && IsDataValid())
		{
			if (Data.State == EGridBehavior.Forbidden)
			{
				RouletteGridForbiddenSettings.TipsForbiddenState(Data.GridType, Data.Id);
			}
			else if (Data.State == EGridBehavior.Lock)
			{
				RouletteGridForbiddenSettings.TipsLockState(Data.GridType, Data.Id);
			}
			else
			{
				RouletteExploreSkillController.Instance.UseStuntExploreId((ERouletteExploreId)Data.Id);
			}
		}
	}
}
