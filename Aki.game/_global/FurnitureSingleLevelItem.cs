using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

public class FurnitureSingleLevelItem : FurnitureSceneItemBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadAsyncImplement_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public FurnitureSingleLevelItem _003C_003E4__this;

		public Transform rootTransform;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FurnitureSingleLevelItem furnitureSingleLevelItem = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c8;
				}
				Nullable furnitureConfig = FurnitureConfig.Instance.GetFurnitureConfig(furnitureSingleLevelItem.FurnitureConfigId);
				object obj;
				if (!furnitureConfig.HasValue)
				{
					obj = null;
				}
				else
				{
					Furniture valueOrDefault = furnitureConfig.GetValueOrDefault();
					obj = valueOrDefault.PrefabPath;
				}
				string text = (string)obj;
				if (text != null && !StringUtils.IsBlank(text))
				{
					furnitureSingleLevelItem.LevelContext = new FurnitureLevelContext(rootTransform, text);
					val = furnitureSingleLevelItem.LoadLevelInstanceAsync(furnitureSingleLevelItem.LevelContext).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLoadAsyncImplement_003Ed__2>(ref val, ref this);
						return;
					}
					goto IL_00c8;
				}
				result = false;
				goto end_IL_000e;
				IL_00c8:
				result = val.GetResult();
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

	private FurnitureLevelContext? LevelContext;

	public FurnitureSingleLevelItem(int furnitureConfigId)
		: base(furnitureConfigId)
	{
		SceneItemType = EFurnitureSceneItemType.SingleLevel;
	}

	[AsyncStateMachine(typeof(_003CLoadAsyncImplement_003Ed__2))]
	protected override UniTask<bool> LoadAsyncImplement(Transform rootTransform)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadAsyncImplement_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.rootTransform = rootTransform;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadAsyncImplement_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void ShowImplement()
	{
		if (LevelContext != null)
		{
			ShowLevelInstance(LevelContext);
		}
	}

	protected override void HideImplement()
	{
		if (LevelContext != null)
		{
			HideLevelInstance(LevelContext);
		}
	}

	protected override void UnloadImplement()
	{
		if (LevelContext != null)
		{
			UnloadLevelInstance(LevelContext);
			LevelContext = null;
		}
	}
}
