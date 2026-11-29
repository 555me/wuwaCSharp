using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

public class FurnitureSingleEntityItem : FurnitureSceneItemBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadAsyncImplement_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public FurnitureSingleEntityItem _003C_003E4__this;

		public Transform rootTransform;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FurnitureSingleEntityItem furnitureSingleEntityItem = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a4;
				}
				string furnitureSingleEntityPrefabPath = FurnitureModel.Instance.GetFurnitureSingleEntityPrefabPath(furnitureSingleEntityItem.FurnitureConfigId);
				if (furnitureSingleEntityPrefabPath != null && !StringUtils.IsBlank(furnitureSingleEntityPrefabPath))
				{
					furnitureSingleEntityItem.LevelContext = new FurnitureLevelContext(rootTransform, furnitureSingleEntityPrefabPath);
					val = furnitureSingleEntityItem.LoadLevelInstanceAsync(furnitureSingleEntityItem.LevelContext).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLoadAsyncImplement_003Ed__2>(ref val, ref this);
						return;
					}
					goto IL_00a4;
				}
				result = false;
				goto end_IL_000e;
				IL_00a4:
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

	public FurnitureSingleEntityItem(int furnitureConfigId)
		: base(furnitureConfigId)
	{
		SceneItemType = EFurnitureSceneItemType.SingleEntity;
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
