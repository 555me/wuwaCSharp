using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Common.InputView.Model;
using CSharpScript.Game.Module.Personal;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.Common.InputView.Controller;

[Controller(0)]
public class CommonInputViewController : UiControllerBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass4_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003COpenSetVisionEquipGroupName_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<ErrorCode> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass4_0 _003C_003E4__this;

			public string input;

			private Awaiter<ErrorCode> _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0056: Unknown result type (might be due to invalid IL or missing references)
				//IL_005b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0062: Unknown result type (might be due to invalid IL or missing references)
				//IL_001d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Unknown result type (might be due to invalid IL or missing references)
				//IL_0026: Unknown result type (might be due to invalid IL or missing references)
				//IL_002b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0073: Unknown result type (might be due to invalid IL or missing references)
				//IL_0078: Unknown result type (might be due to invalid IL or missing references)
				//IL_003f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0040: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass4_0 obj = _003C_003E4__this;
				ErrorCode result;
				try
				{
					Awaiter<ErrorCode> val;
					if (num != 0)
					{
						val = obj.callBack(input).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ErrorCode>, _003C_003COpenSetVisionEquipGroupName_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					result = val.GetResult();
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

		public Func<string, UniTask<ErrorCode>> callBack;

		[AsyncStateMachine(typeof(_003C_003COpenSetVisionEquipGroupName_003Eb__0_003Ed))]
		internal UniTask<ErrorCode> _003COpenSetVisionEquipGroupName_003Eb__0(string input)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			_003C_003COpenSetVisionEquipGroupName_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ErrorCode>.Create();
			obj._003C_003E4__this = this;
			obj.input = input;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003COpenSetVisionEquipGroupName_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass5_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003COpenChangeVisionEquipGroupName_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<ErrorCode> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass5_0 _003C_003E4__this;

			public string input;

			private Awaiter<ErrorCode> _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0056: Unknown result type (might be due to invalid IL or missing references)
				//IL_005b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0062: Unknown result type (might be due to invalid IL or missing references)
				//IL_001d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Unknown result type (might be due to invalid IL or missing references)
				//IL_0026: Unknown result type (might be due to invalid IL or missing references)
				//IL_002b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0073: Unknown result type (might be due to invalid IL or missing references)
				//IL_0078: Unknown result type (might be due to invalid IL or missing references)
				//IL_003f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0040: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass5_0 obj = _003C_003E4__this;
				ErrorCode result;
				try
				{
					Awaiter<ErrorCode> val;
					if (num != 0)
					{
						val = obj.callBack(input).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ErrorCode>, _003C_003COpenChangeVisionEquipGroupName_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					result = val.GetResult();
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

		public Func<string, UniTask<ErrorCode>> callBack;

		[AsyncStateMachine(typeof(_003C_003COpenChangeVisionEquipGroupName_003Eb__0_003Ed))]
		internal UniTask<ErrorCode> _003COpenChangeVisionEquipGroupName_003Eb__0(string input)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			_003C_003COpenChangeVisionEquipGroupName_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ErrorCode>.Create();
			obj._003C_003E4__this = this;
			obj.input = input;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003COpenChangeVisionEquipGroupName_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass6_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003COpenSetPhantomArenaDeckName_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<ErrorCode> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass6_0 _003C_003E4__this;

			public string input;

			private Awaiter<ErrorCode> _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0056: Unknown result type (might be due to invalid IL or missing references)
				//IL_005b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0062: Unknown result type (might be due to invalid IL or missing references)
				//IL_001d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Unknown result type (might be due to invalid IL or missing references)
				//IL_0026: Unknown result type (might be due to invalid IL or missing references)
				//IL_002b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0073: Unknown result type (might be due to invalid IL or missing references)
				//IL_0078: Unknown result type (might be due to invalid IL or missing references)
				//IL_003f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0040: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass6_0 obj = _003C_003E4__this;
				ErrorCode result;
				try
				{
					Awaiter<ErrorCode> val;
					if (num != 0)
					{
						val = obj.callBack(input).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ErrorCode>, _003C_003COpenSetPhantomArenaDeckName_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					result = val.GetResult();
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

		public Func<string, UniTask<ErrorCode>> callBack;

		[AsyncStateMachine(typeof(_003C_003COpenSetPhantomArenaDeckName_003Eb__0_003Ed))]
		internal UniTask<ErrorCode> _003COpenSetPhantomArenaDeckName_003Eb__0(string input)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			_003C_003COpenSetPhantomArenaDeckName_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ErrorCode>.Create();
			obj._003C_003E4__this = this;
			obj.input = input;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003COpenSetPhantomArenaDeckName_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass7_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003COpenSetPhantomManageConfigName_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<ErrorCode> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass7_0 _003C_003E4__this;

			public string input;

			private Awaiter<ErrorCode> _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0056: Unknown result type (might be due to invalid IL or missing references)
				//IL_005b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0062: Unknown result type (might be due to invalid IL or missing references)
				//IL_001d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Unknown result type (might be due to invalid IL or missing references)
				//IL_0026: Unknown result type (might be due to invalid IL or missing references)
				//IL_002b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0073: Unknown result type (might be due to invalid IL or missing references)
				//IL_0088: Unknown result type (might be due to invalid IL or missing references)
				//IL_003f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0040: Unknown result type (might be due to invalid IL or missing references)
				//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass7_0 obj = _003C_003E4__this;
				ErrorCode result2;
				try
				{
					Awaiter<ErrorCode> val;
					if (num != 0)
					{
						val = obj.callBack(input).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ErrorCode>, _003C_003COpenSetPhantomManageConfigName_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					ErrorCode result = val.GetResult();
					UiManager.Instance.CloseView(EUiViewName.PhantomManageConfigRenameInputView);
					result2 = result;
				}
				catch (Exception exception)
				{
					_003C_003E1__state = -2;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetResult(result2);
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

		public Func<string, UniTask<ErrorCode>> callBack;

		[AsyncStateMachine(typeof(_003C_003COpenSetPhantomManageConfigName_003Eb__0_003Ed))]
		internal UniTask<ErrorCode> _003COpenSetPhantomManageConfigName_003Eb__0(string input)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			_003C_003COpenSetPhantomManageConfigName_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ErrorCode>.Create();
			obj._003C_003E4__this = this;
			obj.input = input;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003COpenSetPhantomManageConfigName_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass8_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003COpenMotorcycleDiyNameInputView_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<ErrorCode> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass8_0 _003C_003E4__this;

			public string input;

			private Awaiter<ErrorCode> _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0056: Unknown result type (might be due to invalid IL or missing references)
				//IL_005b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0062: Unknown result type (might be due to invalid IL or missing references)
				//IL_001d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Unknown result type (might be due to invalid IL or missing references)
				//IL_0026: Unknown result type (might be due to invalid IL or missing references)
				//IL_002b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0073: Unknown result type (might be due to invalid IL or missing references)
				//IL_0078: Unknown result type (might be due to invalid IL or missing references)
				//IL_003f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0040: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass8_0 obj = _003C_003E4__this;
				ErrorCode result;
				try
				{
					Awaiter<ErrorCode> val;
					if (num != 0)
					{
						val = obj.callBack(input).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ErrorCode>, _003C_003COpenMotorcycleDiyNameInputView_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					result = val.GetResult();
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

		public Func<string, UniTask<ErrorCode>> callBack;

		[AsyncStateMachine(typeof(_003C_003COpenMotorcycleDiyNameInputView_003Eb__0_003Ed))]
		internal UniTask<ErrorCode> _003COpenMotorcycleDiyNameInputView_003Eb__0(string input)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			_003C_003COpenMotorcycleDiyNameInputView_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ErrorCode>.Create();
			obj._003C_003E4__this = this;
			obj.input = input;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003COpenMotorcycleDiyNameInputView_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	private static CommonInputViewController? _Instance;

	public static CommonInputViewController Instance => _Instance;

	public void OpenSetRoleNameInputView()
	{
		string playerName = FunctionModel.Instance.GetPlayerName();
		string textContentIdById = TextConfig.Instance.GetTextContentIdById("SetName");
		ICommonInputViewData param = new CommonInputViewData
		{
			TitleTextArgs = new TableTextArgNew(textContentIdById),
			ConfirmFunc = PersonalController.Instance.RequestModifyName,
			InputText = playerName,
			DefaultText = ConfigMultiTextLang.GetLocalTextNew("PrefabTextItem_3848209236_Text", (string)null),
			IsCheckNone = true,
			NeedFunctionButton = false,
			BottomTipsText = string.Empty,
			NeedCheckBlank = true
		};
		UiManager.Instance.OpenView(EUiViewName.CommonModifyNameInputView, param);
	}

	public void OpenSetPlayerRemarkNameInputView()
	{
		Func<string, UniTask<ErrorCode>> confirmFunc = [AsyncStateMachine(typeof(_003C_003Ec._003C_003COpenSetPlayerRemarkNameInputView_003Eb__1_0_003Ed))] (string input) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec._003C_003COpenSetPlayerRemarkNameInputView_003Eb__1_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ErrorCode>.Create();
			obj.input = input;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec._003C_003COpenSetPlayerRemarkNameInputView_003Eb__1_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		};
		string text = FriendModel.Instance.GetSelectedPlayerOrItemInstance()?.FriendRemark;
		if (StringUtils.IsEmpty(text))
		{
			text = FriendModel.Instance.GetSelectedPlayerOrItemInstance()?.PlayerName;
		}
		string textContentIdById = TextConfig.Instance.GetTextContentIdById("SetRemark");
		ICommonInputViewData param = new CommonInputViewData
		{
			TitleTextArgs = new TableTextArgNew(textContentIdById),
			ConfirmFunc = confirmFunc,
			InputText = text,
			DefaultText = ConfigMultiTextLang.GetLocalTextNew("PrefabTextItem_3848209236_Text", (string)null),
			IsCheckNone = false,
			NeedFunctionButton = false,
			BottomTipsText = string.Empty,
			NeedCheckBlank = true
		};
		UiManager.Instance.OpenView(EUiViewName.CommonSingleInputView, param);
	}

	public void OpenPersonalSignInputView()
	{
		string signature = PersonalModel.Instance.GetSignature();
		string textContentIdById = TextConfig.Instance.GetTextContentIdById("SetSign");
		ICommonInputViewData param = new CommonInputViewData
		{
			TitleTextArgs = new TableTextArgNew(textContentIdById),
			ConfirmFunc = PersonalController.Instance.RequestModifySignature,
			DefaultText = TextConfig.Instance.GetTextById("ComplianceWithTheLaw"),
			InputText = signature,
			IsCheckNone = false,
			NeedFunctionButton = false,
			BottomTipsText = string.Empty,
			NeedCheckBlank = true
		};
		UiManager.Instance.OpenView(EUiViewName.CommonMultiInputView, param);
	}

	public void OpenCdKeyInputView()
	{
		Func<string, UniTask<ErrorCode>> confirmFunc = [AsyncStateMachine(typeof(_003C_003Ec._003C_003COpenCdKeyInputView_003Eb__3_0_003Ed))] (string input) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec._003C_003COpenCdKeyInputView_003Eb__3_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ErrorCode>.Create();
			obj.input = input;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec._003C_003COpenCdKeyInputView_003Eb__3_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		};
		ICommonInputViewData param = new CommonInputViewData
		{
			TitleTextArgs = new TableTextArgNew("PrefabTextItem_CDKey_Title"),
			ConfirmFunc = confirmFunc,
			DefaultText = (ConfigMultiTextLang.GetLocalTextNew("CDKey_InputEmpty", (string)null) ?? string.Empty),
			InputText = string.Empty,
			IsCheckNone = true,
			NeedFunctionButton = true,
			BottomTipsText = string.Empty,
			NeedCheckBlank = true
		};
		UiManager.Instance.OpenView(EUiViewName.CdKeyInputView, param);
	}

	public void OpenSetVisionEquipGroupName(string bottomText, Func<string, UniTask<ErrorCode>> callBack, string startInputText = "")
	{
		_003C_003Ec__DisplayClass4_0 obj = new _003C_003Ec__DisplayClass4_0();
		obj.callBack = callBack;
		Func<string, UniTask<ErrorCode>> confirmFunc = [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass4_0._003C_003COpenSetVisionEquipGroupName_003Eb__0_003Ed))] (string input) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass4_0._003C_003COpenSetVisionEquipGroupName_003Eb__0_003Ed obj2 = default;
			obj2._003C_003Et__builder = AsyncUniTaskMethodBuilder<ErrorCode>.Create();
			obj2._003C_003E4__this = obj;
			obj2.input = input;
			obj2._003C_003E1__state = -1;
			obj2._003C_003Et__builder.Start<_003C_003Ec__DisplayClass4_0._003C_003COpenSetVisionEquipGroupName_003Eb__0_003Ed>(ref obj2);
			return obj2._003C_003Et__builder.Task;
		};
		ICommonInputViewData param = new CommonInputViewData
		{
			TitleTextArgs = new TableTextArgNew("VisionAssembleSaveTips"),
			ConfirmFunc = confirmFunc,
			InputText = startInputText,
			DefaultText = ConfigMultiTextLang.GetLocalTextNew("VisionAssembleInputTips", (string)null),
			IsCheckNone = true,
			NeedFunctionButton = false,
			BottomTipsText = bottomText,
			BottomTipsColor = "000000",
			NeedCheckBlank = true
		};
		UiManager.Instance.OpenView(EUiViewName.VisionAssembleInputView, param);
	}

	public void OpenChangeVisionEquipGroupName(string bottomText, Func<string, UniTask<ErrorCode>> callBack)
	{
		_003C_003Ec__DisplayClass5_0 obj = new _003C_003Ec__DisplayClass5_0();
		obj.callBack = callBack;
		Func<string, UniTask<ErrorCode>> confirmFunc = [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass5_0._003C_003COpenChangeVisionEquipGroupName_003Eb__0_003Ed))] (string input) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass5_0._003C_003COpenChangeVisionEquipGroupName_003Eb__0_003Ed obj2 = default;
			obj2._003C_003Et__builder = AsyncUniTaskMethodBuilder<ErrorCode>.Create();
			obj2._003C_003E4__this = obj;
			obj2.input = input;
			obj2._003C_003E1__state = -1;
			obj2._003C_003Et__builder.Start<_003C_003Ec__DisplayClass5_0._003C_003COpenChangeVisionEquipGroupName_003Eb__0_003Ed>(ref obj2);
			return obj2._003C_003Et__builder.Task;
		};
		ICommonInputViewData param = new CommonInputViewData
		{
			TitleTextArgs = new TableTextArgNew("VisionAssembleChangeNameTips"),
			ConfirmFunc = confirmFunc,
			InputText = string.Empty,
			DefaultText = ConfigMultiTextLang.GetLocalTextNew("VisionAssembleInputTips", (string)null),
			IsCheckNone = false,
			NeedFunctionButton = false,
			BottomTipsText = bottomText,
			BottomTipsColor = "000000"
		};
		UiManager.Instance.OpenView(EUiViewName.CommonSingleInputView, param);
	}

	public void OpenSetPhantomArenaDeckName(string bottomText, Func<string, UniTask<ErrorCode>> callBack, string startInputText = "")
	{
		_003C_003Ec__DisplayClass6_0 obj = new _003C_003Ec__DisplayClass6_0();
		obj.callBack = callBack;
		Func<string, UniTask<ErrorCode>> confirmFunc = [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass6_0._003C_003COpenSetPhantomArenaDeckName_003Eb__0_003Ed))] (string input) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass6_0._003C_003COpenSetPhantomArenaDeckName_003Eb__0_003Ed obj2 = default;
			obj2._003C_003Et__builder = AsyncUniTaskMethodBuilder<ErrorCode>.Create();
			obj2._003C_003E4__this = obj;
			obj2.input = input;
			obj2._003C_003E1__state = -1;
			obj2._003C_003Et__builder.Start<_003C_003Ec__DisplayClass6_0._003C_003COpenSetPhantomArenaDeckName_003Eb__0_003Ed>(ref obj2);
			return obj2._003C_003Et__builder.Task;
		};
		ICommonInputViewData param = new CommonInputViewData
		{
			TitleTextArgs = new TableTextArgNew("PhantomBattle_1076"),
			ConfirmFunc = confirmFunc,
			InputText = startInputText,
			DefaultText = ConfigMultiTextLang.GetLocalTextNew("PhantomBattle_1077", (string)null),
			IsCheckNone = true,
			NeedFunctionButton = false,
			BottomTipsText = bottomText,
			BottomTipsColor = "000000",
			NeedCheckBlank = true
		};
		UiManager.Instance.OpenView(EUiViewName.DeckRenameInputView, param);
	}

	public void OpenSetPhantomManageConfigName(string inputText, Func<string, UniTask<ErrorCode>> callBack, string bottomText = "")
	{
		_003C_003Ec__DisplayClass7_0 obj = new _003C_003Ec__DisplayClass7_0();
		obj.callBack = callBack;
		Func<string, UniTask<ErrorCode>> confirmFunc = [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass7_0._003C_003COpenSetPhantomManageConfigName_003Eb__0_003Ed))] (string input) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass7_0._003C_003COpenSetPhantomManageConfigName_003Eb__0_003Ed obj2 = default;
			obj2._003C_003Et__builder = AsyncUniTaskMethodBuilder<ErrorCode>.Create();
			obj2._003C_003E4__this = obj;
			obj2.input = input;
			obj2._003C_003E1__state = -1;
			obj2._003C_003Et__builder.Start<_003C_003Ec__DisplayClass7_0._003C_003COpenSetPhantomManageConfigName_003Eb__0_003Ed>(ref obj2);
			return obj2._003C_003Et__builder.Task;
		};
		ICommonInputViewData param = new CommonInputViewData
		{
			TitleTextArgs = new TableTextArgNew("PhantomProject_Name"),
			ConfirmFunc = confirmFunc,
			InputText = inputText,
			DefaultText = ConfigMultiTextLang.GetLocalTextNew("PhantomProject_Tips01", (string)null),
			IsCheckNone = true,
			NeedFunctionButton = false,
			BottomTipsText = bottomText,
			BottomTipsColor = "000000",
			NeedCheckBlank = true
		};
		UiManager.Instance.OpenView(EUiViewName.PhantomManageConfigRenameInputView, param);
	}

	public void OpenMotorcycleDiyNameInputView(Func<string, UniTask<ErrorCode>> callBack, string initialInputText = "")
	{
		_003C_003Ec__DisplayClass8_0 obj = new _003C_003Ec__DisplayClass8_0();
		obj.callBack = callBack;
		Func<string, UniTask<ErrorCode>> confirmFunc = [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass8_0._003C_003COpenMotorcycleDiyNameInputView_003Eb__0_003Ed))] (string input) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass8_0._003C_003COpenMotorcycleDiyNameInputView_003Eb__0_003Ed obj2 = default;
			obj2._003C_003Et__builder = AsyncUniTaskMethodBuilder<ErrorCode>.Create();
			obj2._003C_003E4__this = obj;
			obj2.input = input;
			obj2._003C_003E1__state = -1;
			obj2._003C_003Et__builder.Start<_003C_003Ec__DisplayClass8_0._003C_003COpenMotorcycleDiyNameInputView_003Eb__0_003Ed>(ref obj2);
			return obj2._003C_003Et__builder.Task;
		};
		ICommonInputViewData param = new CommonInputViewData
		{
			TitleTextArgs = new TableTextArgNew("DIYProjectEditName"),
			ConfirmFunc = confirmFunc,
			DefaultText = (ConfigMultiTextLang.GetLocalTextNew("DIYProjectDefaultName", (string)null) ?? string.Empty),
			InputText = initialInputText,
			IsCheckNone = true,
			NeedFunctionButton = false,
			BottomTipsText = string.Empty,
			BottomTipsColor = "000000",
			NeedCheckBlank = true
		};
		UiManager.Instance.OpenView(EUiViewName.MotorcycleDiyNameInputView, param);
	}

	public void OpenRenameFormationInputView(Func<string, UniTask<ErrorCode>> callBack, string startInputText = "", string? currentDisplayName = null)
	{
		CommonInputViewData commonInputViewData = new CommonInputViewData();
		commonInputViewData.TitleTextArgs = new TableTextArgNew("Team_EditNameBox");
		commonInputViewData.ConfirmFunc = callBack;
		commonInputViewData.InputText = startInputText;
		commonInputViewData.DefaultText = ConfigMultiTextLang.GetLocalTextNew("PrefabTextItem_3848209236_Text", (string)null) ?? string.Empty;
		commonInputViewData.IsCheckNone = false;
		commonInputViewData.NeedFunctionButton = false;
		commonInputViewData.BottomTipsText = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("Team_EditName", (string)null) ?? string.Empty, new string[1] { currentDisplayName ?? startInputText });
		commonInputViewData.BottomTipsColor = "000000";
		commonInputViewData.NeedCheckBlank = true;
		ICommonInputViewData param = commonInputViewData;
		UiManager.Instance.OpenView(EUiViewName.CommonSingleInputView, param);
	}

	public static CommonInputViewController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new CommonInputViewController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static CommonInputViewController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
