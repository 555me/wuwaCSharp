using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Character.Common.Component.Explore;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

public class RouletteGridExplore : RouletteGridBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__0 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RouletteGridExplore _003C_003E4__this;

		private ExploreTools _003CskillData_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RouletteGridExplore rouletteGridExplore = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e4;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_019c;
				}
				rouletteGridExplore.IsIconTexture = false;
				if (rouletteGridExplore.Data != null)
				{
					rouletteGridExplore.Data.ShowNum = false;
					if (rouletteGridExplore.IsDataValid())
					{
						UniTask val2;
						if (!RouletteModel.Instance.UnlockExploreSkillDataMap.TryGetValue(rouletteGridExplore.Data.Id, out _003CskillData_003E5__2))
						{
							rouletteGridExplore.Data.Name = "Fishing_SkillUnlock";
							string resourcePath = UiResourceConfig.Instance.GetResourcePath("SP_RouletteGridLock");
							val2 = rouletteGridExplore.LoadSpriteIcon(resourcePath);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__0>(ref val, ref this);
								return;
							}
							goto IL_00e4;
						}
						rouletteGridExplore.Data.Name = _003CskillData_003E5__2.Name;
						rouletteGridExplore.Data.ShowNum = RouletteModel.Instance.IsExploreSkillHasNumBySkillData(_003CskillData_003E5__2);
						rouletteGridExplore.Data.DataNum = RouletteModel.Instance.GetExploreSkillShowNumBySkillData(_003CskillData_003E5__2);
						val2 = rouletteGridExplore.LoadSpriteIcon(_003CskillData_003E5__2.Icon);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__0>(ref val, ref this);
							return;
						}
						goto IL_019c;
					}
				}
				goto end_IL_000e;
				IL_00e4:
				val.GetResult();
				goto end_IL_000e;
				IL_019c:
				val.GetResult();
				rouletteGridExplore.Data.UseType = (EGridUseType)_003CskillData_003E5__2.UseType;
				_003CskillData_003E5__2 = default;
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
		if (!bSelect || !IsDataValid() || Data == null)
		{
			return;
		}
		if (Data.State == EGridBehavior.Forbidden)
		{
			RouletteGridForbiddenSettings.TipsForbiddenState(Data.GridType, Data.Id);
			return;
		}
		if (Data.State == EGridBehavior.Lock)
		{
			RouletteGridForbiddenSettings.TipsLockState(Data.GridType, Data.Id);
			return;
		}
		switch (Data.UseType)
		{
		case EGridUseType.SwitchOnly:
		{
			int id = Data.Id;
			CharacterExploreModel.Instance.SetExploreSkillId(id, EExploreSkillLayer.Roulette, "RouletteGridExplore.OnSelect");
			RouletteController.Instance.ExploreSkillSetRequest(id, (bool success) =>
			{
				if (success)
				{
					AudioSystem.Instance.PostEvent("play_ui_fx_spl_roulette_new_equip");
				}
			});
			EventSystem.Instance.Emit(EEventName.ChangeVisionSkillByTab, Data.Id);
			break;
		}
		case EGridUseType.FunctionOnly:
			RouletteExploreSkillController.Instance.UseRouletteExploreId((ERouletteExploreId)Data.Id);
			break;
		}
	}
}
