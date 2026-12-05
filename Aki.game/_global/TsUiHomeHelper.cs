using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.UiComponent.UiHomeButton;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/Module/UiComponent/UiHomeButton/TsUiHomeHelper.TsUiHomeHelper_C")]
public class TsUiHomeHelper : ULGUIBehaviour, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateHomeBtnAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TsUiHomeHelper _003C_003E4__this;

		public int homeBtnStyle;

		public bool snapSize;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TsUiHomeHelper tsUiHomeHelper = _003C_003E4__this;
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
				if (tsUiHomeHelper.HomeBtnItem == null)
				{
					tsUiHomeHelper.HomeBtnItem = new HomeBtnItem();
					Nullable config = ConfigHomeBtnStyleById.GetConfig(homeBtnStyle, true);
					if (config.HasValue)
					{
						tsUiHomeHelper.HomeBtnItem.SetFunction(tsUiHomeHelper.OnBtnClick);
						tsUiHomeHelper.HomeBtnItem.SetHomeBtnStyle(homeBtnStyle);
						tsUiHomeHelper.HomeBtnItem.SetSnapSize(snapSize);
						HomeBtnItem? homeBtnItem = tsUiHomeHelper.HomeBtnItem;
						HomeBtnStyle value = config.Value;
						UniTask val2 = homeBtnItem.CreateThenShowByResourceIdAsync(value.ResourceId, TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)tsUiHomeHelper).RootUIComp));
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateHomeBtnAsync_003Ed__3>(ref val, ref this);
							return;
						}
						goto IL_00f6;
					}
				}
				goto end_IL_000e;
				IL_00f6:
				val.GetResult();
				tsUiHomeHelper.HasCreate = true;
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

	private bool HasCreate;

	private HomeBtnItem? HomeBtnItem;

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/Module/UiComponent/UiHomeButton/TsUiHomeHelper.TsUiHomeHelper_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public void CreateHomeBtn(int homeBtnStyle, bool snapSize = false)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (HasCreate)
		{
			Log.Instance.Error((ELogModule)287, (ELogAuthor)88, "Home键被重复创建", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			UniTaskExtensions.Forget(CreateHomeBtnAsync(homeBtnStyle, snapSize));
		}
	}

	[AsyncStateMachine(typeof(_003CCreateHomeBtnAsync_003Ed__3))]
	private UniTask CreateHomeBtnAsync(int homeBtnStyle, bool snapSize = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateHomeBtnAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.homeBtnStyle = homeBtnStyle;
		obj.snapSize = snapSize;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateHomeBtnAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnBtnClick()
	{
		HomeBtnController.Instance.ExecuteBtnClick();
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/Module/UiComponent/UiHomeButton/TsUiHomeHelper.TsUiHomeHelper_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsUiHomeHelper()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsUiHomeHelper(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsUiHomeHelper(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
