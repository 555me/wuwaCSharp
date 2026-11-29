using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.SignalDeviceControl.SiganalDeviceUIItem;

public class LinkingDotItem : UiPanelBase
{
	public enum EComponents
	{
		SprDot,
		SprDotLight,
		SprCorner,
		SprCornerLight,
		PnlRota,
		SprUpper,
		SprRay,
		FxBoost,
		SprAnimLine,
		SprAnimLine1,
		SprAnimDot,
		AniCube,
		UINiagaraActor4,
		UiItem_LinkingCMDot
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnLinked_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LinkingDotItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LinkingDotItem linkingDotItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b7;
				}
				if (SignalDeviceModel.Instance.ViewType == EViewType.ChasingMoon)
				{
					((UUIItem)linkingDotItem.SprAnimDot).SetUIActive(true);
					UUISprite? sprite = linkingDotItem.GetSprite(11);
					if (sprite != null)
					{
						((UUIItem)sprite).SetUIActive(true);
					}
					CustomPromise<bool> stopPromise = new CustomPromise<bool>();
					UniTask val2 = linkingDotItem.LevelSequencePlayer.PlaySequenceAsync("Activate", stopPromise);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnLinked_003Ed__28>(ref val, ref this);
						return;
					}
					goto IL_00b7;
				}
				linkingDotItem.SetLight(isLight: true);
				goto end_IL_000e;
				IL_00b7:
				val.GetResult();
				((UUISelectableComponent)linkingDotItem.GetExtendToggle(13)).AllowEventBubbleUp = false;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnPressed_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LinkingDotItem _003C_003E4__this;

		public bool isDown;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LinkingDotItem linkingDotItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b7;
				}
				if (SignalDeviceModel.Instance.ViewType == EViewType.ChasingMoon)
				{
					((UUIItem)linkingDotItem.SprAnimDot).SetUIActive(true);
					string sequenceName = (isDown ? "PressDown" : "PressUp");
					CustomPromise<bool> stopPromise = new CustomPromise<bool>();
					UniTask val2 = linkingDotItem.LevelSequencePlayer.PlaySequenceAsync(sequenceName, stopPromise);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPressed_003Ed__27>(ref val, ref this);
						return;
					}
					goto IL_00b7;
				}
				linkingDotItem.SetLight(isDown);
				goto end_IL_000e;
				IL_00b7:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CResetIcon_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LinkingDotItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LinkingDotItem linkingDotItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b7;
				}
				if (SignalDeviceModel.Instance.ViewType == EViewType.ChasingMoon)
				{
					((UUIItem)linkingDotItem.SprAnimDot).SetUIActive(false);
					UUISprite? sprite = linkingDotItem.GetSprite(11);
					if (sprite != null)
					{
						((UUIItem)sprite).SetUIActive(false);
					}
					CustomPromise<bool> stopPromise = new CustomPromise<bool>();
					UniTask val2 = linkingDotItem.LevelSequencePlayer.PlaySequenceAsync("PressUp", stopPromise);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CResetIcon_003Ed__26>(ref val, ref this);
						return;
					}
					goto IL_00b7;
				}
				linkingDotItem.SetLight(isLight: false);
				goto end_IL_000e;
				IL_00b7:
				val.GetResult();
				((UUISelectableComponent)linkingDotItem.GetExtendToggle(13)).AllowEventBubbleUp = true;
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

	private UUISprite? SprDot;

	private UUISprite? SprDotLight;

	private UUISprite? SprCorner;

	private UUISprite? SprCornerLight;

	private UUISprite? SprRay;

	private UUISprite? SprUpper;

	private UUIItem? PnlRota;

	private UUIItem? FxBoost;

	private UUISprite? SprAnimLine;

	private UUISprite? SprAnimLineWhite;

	private UUISprite? SprAnimDot;

	private LevelSequencePlayer? LevelSequencePlayer;

	[StaticVariableRuleIgnore]
	private static readonly Dictionary<EPieceColorType, string> ColorDotIconMap = new Dictionary<EPieceColorType, string>
	{
		{
			(EPieceColorType)3,
			"SP_DotBlue"
		},
		{
			(EPieceColorType)4,
			"SP_DotGreen"
		},
		{
			(EPieceColorType)1,
			"SP_DotRed"
		},
		{
			(EPieceColorType)2,
			"SP_DotYellow"
		}
	};

	[StaticVariableRuleIgnore]
	private static readonly Dictionary<EPieceColorType, string> ColorCornerIconMap = new Dictionary<EPieceColorType, string>
	{
		{
			(EPieceColorType)3,
			"SP_CornerBlue"
		},
		{
			(EPieceColorType)4,
			"SP_CornerGreen"
		},
		{
			(EPieceColorType)1,
			"SP_CornerRed"
		},
		{
			(EPieceColorType)2,
			"SP_CornerYellow"
		}
	};

	[StaticVariableRuleIgnore]
	protected static readonly Dictionary<EPieceColorType, string> ColorRayIconMap = new Dictionary<EPieceColorType, string>
	{
		{
			(EPieceColorType)3,
			"SP_LineBlue"
		},
		{
			(EPieceColorType)4,
			"SP_LineGreen"
		},
		{
			(EPieceColorType)1,
			"SP_LineRed"
		},
		{
			(EPieceColorType)2,
			"SP_LineYellow"
		}
	};

	[StaticVariableRuleIgnore]
	private static readonly Dictionary<EPieceColorType, string> ColorAnimLineMap = new Dictionary<EPieceColorType, string>
	{
		{
			(EPieceColorType)3,
			"SP_AnimLineBlue"
		},
		{
			(EPieceColorType)4,
			"SP_AnimLineGreen"
		},
		{
			(EPieceColorType)1,
			"SP_AnimLineRed"
		},
		{
			(EPieceColorType)2,
			"SP_AnimLineYellow"
		}
	};

	[StaticVariableRuleIgnore]
	private static readonly Dictionary<EPieceColorType, string> ColorAnimDotMap = new Dictionary<EPieceColorType, string>
	{
		{
			(EPieceColorType)3,
			"SP_AnimDotBlue"
		},
		{
			(EPieceColorType)4,
			"SP_AnimDotGreen"
		},
		{
			(EPieceColorType)1,
			"SP_AnimDotRed"
		},
		{
			(EPieceColorType)2,
			"SP_AnimDotYellow"
		}
	};

	[StaticVariableRuleIgnore]
	protected static readonly Dictionary<EPieceColorType, string> ColorMap = new Dictionary<EPieceColorType, string>
	{
		{
			(EPieceColorType)3,
			"3B82B9FF"
		},
		{
			(EPieceColorType)4,
			"64945FFF"
		},
		{
			(EPieceColorType)1,
			"B93B3CFF"
		},
		{
			(EPieceColorType)2,
			"B9823BFF"
		}
	};

	[StaticVariableRuleIgnore]
	protected static readonly Dictionary<EPieceColorType, string> CmColorMap = new Dictionary<EPieceColorType, string>
	{
		{
			(EPieceColorType)3,
			"5CA1FF88"
		},
		{
			(EPieceColorType)4,
			"96FF5C88"
		},
		{
			(EPieceColorType)1,
			"FFA15C88"
		},
		{
			(EPieceColorType)2,
			"FFB85C88"
		}
	};

	[StaticVariableRuleIgnore]
	protected static readonly Dictionary<EPieceColorType, string> CmAnimColorMap = new Dictionary<EPieceColorType, string>
	{
		{
			(EPieceColorType)3,
			"00FBE7FF"
		},
		{
			(EPieceColorType)4,
			"DFFF55FF"
		},
		{
			(EPieceColorType)1,
			"FFA73FFF"
		},
		{
			(EPieceColorType)2,
			"FAE56CFF"
		}
	};

	[StaticVariableRuleIgnore]
	protected static readonly Dictionary<EPieceColorType, string> FxColorMap = new Dictionary<EPieceColorType, string>
	{
		{
			(EPieceColorType)3,
			"41AEFBFF"
		},
		{
			(EPieceColorType)4,
			"4F8040FF"
		},
		{
			(EPieceColorType)1,
			"F0477EFF"
		},
		{
			(EPieceColorType)2,
			"F8E56CFF"
		}
	};

	protected override void OnRegisterComponent()
	{
		List<(int, Type)> list;
		if (SignalDeviceModel.Instance.ViewType != EViewType.ChasingMoon)
		{
			int num = 8;
			list = new List<(int, Type)>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
			int num2 = 0;
			span[num2] = (0, typeof(UUISprite));
			num2++;
			span[num2] = (1, typeof(UUISprite));
			num2++;
			span[num2] = (2, typeof(UUISprite));
			num2++;
			span[num2] = (3, typeof(UUISprite));
			num2++;
			span[num2] = (6, typeof(UUISprite));
			num2++;
			span[num2] = (5, typeof(UUISprite));
			num2++;
			span[num2] = (4, typeof(UUIItem));
			num2++;
			span[num2] = (7, typeof(UUIItem));
		}
		else
		{
			int num2 = 14;
			list = new List<(int, Type)>(num2);
			CollectionsMarshal.SetCount(list, num2);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
			int num = 0;
			span[num] = (0, typeof(UUISprite));
			num++;
			span[num] = (1, typeof(UUISprite));
			num++;
			span[num] = (2, typeof(UUISprite));
			num++;
			span[num] = (3, typeof(UUISprite));
			num++;
			span[num] = (6, typeof(UUISprite));
			num++;
			span[num] = (5, typeof(UUISprite));
			num++;
			span[num] = (4, typeof(UUIItem));
			num++;
			span[num] = (7, typeof(UUIItem));
			num++;
			span[num] = (8, typeof(UUISprite));
			num++;
			span[num] = (9, typeof(UUISprite));
			num++;
			span[num] = (10, typeof(UUISprite));
			num++;
			span[num] = (11, typeof(UUISprite));
			num++;
			span[num] = (12, typeof(UUIItem));
			num++;
			span[num] = (13, typeof(UUIExtendToggle));
		}
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		SprDot = GetSprite(0);
		SprDotLight = GetSprite(1);
		SprCorner = GetSprite(2);
		SprCornerLight = GetSprite(3);
		SprRay = GetSprite(6);
		SprUpper = GetSprite(5);
		PnlRota = GetItem(4);
		FxBoost = GetItem(7);
		UUISprite? sprDot = SprDot;
		if (sprDot != null)
		{
			((UUIItem)sprDot).SetUIActive(false);
		}
		UUISprite? sprDotLight = SprDotLight;
		if (sprDotLight != null)
		{
			((UUIItem)sprDotLight).SetUIActive(false);
		}
		UUISprite? sprCorner = SprCorner;
		if (sprCorner != null)
		{
			((UUIItem)sprCorner).SetUIActive(false);
		}
		UUISprite? sprCornerLight = SprCornerLight;
		if (sprCornerLight != null)
		{
			((UUIItem)sprCornerLight).SetUIActive(false);
		}
		UUISprite? sprRay = SprRay;
		if (sprRay != null)
		{
			((UUIItem)sprRay).SetUIActive(false);
		}
		UUISprite? sprUpper = SprUpper;
		if (sprUpper != null)
		{
			((UUIItem)sprUpper).SetUIActive(false);
		}
		UUIItem? fxBoost = FxBoost;
		if (fxBoost != null)
		{
			fxBoost.SetUIActive(false);
		}
		if (SignalDeviceModel.Instance.ViewType == EViewType.ChasingMoon)
		{
			SprAnimLine = GetSprite(9);
			SprAnimLineWhite = GetSprite(8);
			SprAnimDot = GetSprite(10);
			((UUIItem)SprAnimLine).SetUIActive(false);
			((UUIItem)SprAnimLineWhite).SetUIActive(false);
			((UUIItem)SprAnimDot).SetUIActive(false);
			LevelSequencePlayer = new LevelSequencePlayer(GetRootItem());
		}
		EventSystem.Instance.Add<bool, int, bool, int, bool>(EEventName.OnSignalDeviceLinking, OnSignalDeviceLinking);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnSignalDeviceLinking, (Delegate)new Action<bool, int, bool, int, bool>(OnSignalDeviceLinking));
	}

	public void InitIcon(EPieceColorType color)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		bool flag = SignalDeviceModel.Instance.ViewType == EViewType.ChasingMoon;
		ColorDotIconMap.TryGetValue(color, out string value);
		string text = value + "Light";
		ColorCornerIconMap.TryGetValue(color, out string value2);
		ColorRayIconMap.TryGetValue(color, out string value3);
		if (flag)
		{
			value += "CM";
			text += "CM";
			value2 += "CM";
			value3 += "CM";
		}
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(value);
		SetSpriteByPath(resourcePath, SprDot, setSize: false);
		string resourcePath2 = UiResourceConfig.Instance.GetResourcePath(text);
		SetSpriteByPath(resourcePath2, SprDotLight, setSize: false);
		string resourcePath3 = UiResourceConfig.Instance.GetResourcePath(value2);
		SetSpriteByPath(resourcePath3, SprCornerLight, setSize: false);
		string resourcePath4 = UiResourceConfig.Instance.GetResourcePath(value3);
		SetSpriteByPath(resourcePath4, SprRay, setSize: false);
		ColorMap.TryGetValue(color, out string value4);
		((UUIItem)SprUpper).SetColor(FColor.FromHex(value4));
		FxColorMap.TryGetValue(color, out string value5);
		FxBoost.SetColor(FColor.FromHex(value5));
		if (flag)
		{
			ColorAnimLineMap.TryGetValue(color, out string value6);
			string resourcePath5 = UiResourceConfig.Instance.GetResourcePath(value6);
			SetSpriteByPath(resourcePath5, SprAnimLine, setSize: false);
			ColorAnimDotMap.TryGetValue(color, out string value7);
			string resourcePath6 = UiResourceConfig.Instance.GetResourcePath(value7);
			SetSpriteByPath(resourcePath6, SprAnimDot, setSize: false);
			CmColorMap.TryGetValue(color, out string value8);
			((UUIItem)SprAnimLineWhite).SetColor(FColor.FromHex(value8));
			CmAnimColorMap.TryGetValue(color, out string value9);
			UUISprite? sprite = GetSprite(11);
			if (sprite != null)
			{
				((UUIItem)sprite).SetColor(FColor.FromHex(value9));
			}
			UUISprite? sprite2 = GetSprite(11);
			if (sprite2 != null)
			{
				((UUIItem)sprite2).SetUIActive(false);
			}
			UUIItem? item = GetItem(12);
			if (item != null)
			{
				item.SetColor(FColor.FromHex(value9));
			}
		}
		SetLight(isLight: false);
		ResetIcon();
	}

	[AsyncStateMachine(typeof(_003CResetIcon_003Ed__26))]
	public UniTask ResetIcon()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CResetIcon_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CResetIcon_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnPressed_003Ed__27))]
	public UniTask OnPressed(bool isDown)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnPressed_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.isDown = isDown;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPressed_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnLinked_003Ed__28))]
	public UniTask OnLinked()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnLinked_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnLinked_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetLight(bool isLight)
	{
		((UUIItem)SprDot).SetUIActive(!isLight);
		((UUIItem)SprDotLight).SetUIActive(isLight);
		((UUIItem)SprCorner).SetUIActive(!isLight);
		((UUIItem)SprCornerLight).SetUIActive(isLight);
		if (!isLight)
		{
			SetFxBoost(isLight: false);
		}
	}

	public void SetFxBoost(bool isLight)
	{
		if (SignalDeviceModel.Instance.ViewType != EViewType.ChasingMoon)
		{
			FxBoost.SetUIActive(isLight);
		}
	}

	public void RotateLine(bool isActive, ENeighborType neighborType = ENeighborType.None)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		((UUIItem)SprRay).SetUIActive(isActive);
		((UUIItem)SprUpper).SetUIActive(isActive);
		SignalDeviceModel.Instance.RotateMap.TryGetValue(neighborType, out var value);
		Rotator cacheRotator = SignalDeviceModel.Instance.CacheRotator;
		cacheRotator.Yaw = value + 90;
		UUIItem? pnlRota = PnlRota;
		FRotator val = cacheRotator.ToUeRotator();
		pnlRota.SetUIRelativeRotation(ref val);
	}

	private void OnSignalDeviceLinking(bool isAdd, int from, bool isFromDot, int to, bool isToDot)
	{
	}
}
