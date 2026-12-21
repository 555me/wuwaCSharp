using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using CSharpScript.Core.Common;
using CSharpScript.Game;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class LguiUtil : Singleton
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadPrefabByAsync_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<AActor> _003C_003Et__builder;

		public UWorld world;

		public string path;

		public UUIItem parent;

		public string memoryTag;

		public EResourceLoadPriority priority;

		private Awaiter<AActor?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AActor result;
			try
			{
				Awaiter<AActor> val;
				if (num != 0)
				{
					if (world == null)
					{
						world = GlobalData.World;
					}
					CustomPromise<AActor?> promise = new CustomPromise<AActor>();
					LguiPrefabManager.Instance.LoadPrefabAsync(path, parent, (AActor? actor, string _, ELguiLoadResultType _) =>
					{
						promise.SetResult(actor);
					}, memoryTag, priority, world);
					val = promise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CLoadPrefabByAsync_003Ed__32>(ref val, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadPrefabByResourceIdAsync_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<AActor> _003C_003Et__builder;

		public UWorld world;

		public string resourceId;

		public LguiUtil _003C_003E4__this;

		public UUIItem parent;

		public EResourceLoadPriority priority;

		public string memoryTag;

		private Awaiter<AActor?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LguiUtil lguiUtil = _003C_003E4__this;
			AActor result;
			try
			{
				Awaiter<AActor> val;
				if (num != 0)
				{
					if (world == null)
					{
						world = GlobalData.World;
					}
					string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
					val = lguiUtil.LoadPrefabByAsync(resourcePath, parent, world, priority, memoryTag).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CLoadPrefabByResourceIdAsync_003Ed__31>(ref val, ref this);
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

	private const string PC_KEY_ID = "PcKeyId=";

	private const string GAMEPAD_KEY_ID = "GamepadKeyId=";

	private const string ACTION_ID_KEY = "ActionId=";

	private const string SKILL_ID_KEY = "SkillId=";

	private const string ROLE_ID_KEY = "RoleId=";

	private const string EXPLORE_ID_KEY = "ExploreId=";

	private const string PHANTOM_ID_KEY = "PhantomId=";

	private const string ICON_ID_KEY = "IconId=";

	private const string PC_KEY_ID_MATCH = "PcKeyId=[0-9]+";

	private const string GAMEPAD_KEY_ID_MATCH = "GamepadKeyId=[0-9]+";

	private const string ACTION_ID_MATCH = "ActionId=[0-9]+";

	private const string SKILL_ID_MATCH = "SkillId=[0-9]+";

	private const string ROLE_ID_MATCH = "RoleId=[0-9]+";

	private const string EXPLORE_ID_MATCH = "ExploreId=[0-9]+";

	private const string PHANTOM_ID_MATCH = "PhantomId=[0-9]+";

	private const string ICON_ID_MATCH = "IconId=[0-9]+";

	[StaticVariableRuleIgnore]
	private static Regex pcKeyFormatRegex;

	[StaticVariableRuleIgnore]
	private static Regex gamepadFormatRegex;

	[StaticVariableRuleIgnore]
	private static Regex actionFormatRegex;

	[StaticVariableRuleIgnore]
	private static Regex skillFormatRegex;

	[StaticVariableRuleIgnore]
	private static Regex dtSkillFormatRegex;

	[StaticVariableRuleIgnore]
	private static Regex exploreFormatRegex;

	[StaticVariableRuleIgnore]
	private static Regex phantomFormatRegex;

	[StaticVariableRuleIgnore]
	private static Regex iconFormatRegex;

	[StaticVariableRuleIgnore]
	private static Regex pcKeyIdFormatRegex;

	[StaticVariableRuleIgnore]
	private static Regex gamepadIdFormatRegex;

	[StaticVariableRuleIgnore]
	private static Regex actionIdFormatRegex;

	[StaticVariableRuleIgnore]
	private static Regex skillIdFormatRegex;

	[StaticVariableRuleIgnore]
	private static Regex exploreIdFormatRegex;

	[StaticVariableRuleIgnore]
	private static Regex phantomIdFormatRegex;

	[StaticVariableRuleIgnore]
	private static Regex iconIdFormatRegex;

	private static LguiUtil? _instance;

	public static LguiUtil Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new LguiUtil();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	[AsyncStateMachine(typeof(_003CLoadPrefabByResourceIdAsync_003Ed__31))]
	public UniTask<AActor?> LoadPrefabByResourceIdAsync(string resourceId, UUIItem? parent, UWorld? world = null, EResourceLoadPriority priority = (EResourceLoadPriority)100, string memoryTag = "js_undefined")
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadPrefabByResourceIdAsync_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<AActor>.Create();
		obj._003C_003E4__this = this;
		obj.resourceId = resourceId;
		obj.parent = parent;
		obj.world = world;
		obj.priority = priority;
		obj.memoryTag = memoryTag;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadPrefabByResourceIdAsync_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadPrefabByAsync_003Ed__32))]
	public UniTask<AActor?> LoadPrefabByAsync(string path, UUIItem? parent, UWorld? world = null, EResourceLoadPriority priority = (EResourceLoadPriority)100, string memoryTag = "js_undefined")
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadPrefabByAsync_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<AActor>.Create();
		obj.path = path;
		obj.parent = parent;
		obj.world = world;
		obj.priority = priority;
		obj.memoryTag = memoryTag;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadPrefabByAsync_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public UUIItem CopyItem(UUIItem item, USceneComponent? parent)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		UActorComponent componentByClass = DuplicateActor(((UActorComponent)item).GetOwner(), parent).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
		return (UUIItem)(object)((componentByClass is UUIItem) ? componentByClass : null);
	}

	public AActor? DuplicateActor(AActor actor, USceneComponent? parent)
	{
		return ULGUIBPLibrary.DuplicateActor(actor, parent);
	}

	public void SetLocalText(UUIText? uiText, string textTableId, params IReadOnlyList<object?> args)
	{
		string textContentIdById = TextConfig.Instance.GetTextContentIdById(textTableId);
		SetLocalTextNew(uiText, textContentIdById, args);
	}

	public void SetLocalTextNew(UUIText? uiText, string? textStringId, params IReadOnlyList<object?> args)
	{
		if (uiText == null)
		{
			return;
		}
		uiText.Clear();
		if (args != null)
		{
			foreach (object arg in args)
			{
				if (arg is int num)
				{
					uiText.AddIntArgs(num);
				}
				else if (arg is float num2)
				{
					if (!float.IsInfinity(num2) && !float.IsNaN(num2) && (double)num2 == Math.Truncate(num2))
					{
						uiText.AddIntArgs((int)num2);
					}
					else
					{
						uiText.AddFloatArgs(num2);
					}
				}
				else if (arg is TableTextArgNew tableTextArgNew)
				{
					uiText.AddFormatTableInfoNew(tableTextArgNew.TextKey);
				}
				else if (arg is IReadOnlyList<string> readOnlyList)
				{
					foreach (string item in readOnlyList)
					{
						uiText.AddStringArgs(item);
					}
				}
				else
				{
					uiText.AddStringArgs(arg?.ToString());
				}
			}
		}
		uiText.ShowTextNew(textStringId);
	}

	public void SetLocalTextNew(UUIText? uiText, string textStringId, int[]? args)
	{
		if (uiText == null)
		{
			return;
		}
		uiText.Clear();
		if (args != null)
		{
			foreach (int num in args)
			{
				uiText.AddIntArgs(num);
			}
		}
		uiText.ShowTextNew(textStringId);
	}

	public void SetLocalTextNew(UUIText? uiText, string textStringId, float[]? args)
	{
		if (uiText == null)
		{
			return;
		}
		uiText.Clear();
		if (args != null)
		{
			foreach (float num in args)
			{
				uiText.AddFloatArgs(num);
			}
		}
		uiText.ShowTextNew(textStringId);
	}

	public void SetLocalTextNew(UUIText? uiText, string textStringId, double[]? args)
	{
		if (uiText == null)
		{
			return;
		}
		uiText.Clear();
		if (args != null)
		{
			foreach (double num in args)
			{
				uiText.AddFloatArgs((float)num);
			}
		}
		uiText.ShowTextNew(textStringId);
	}

	public void SetLocalTextNew(UUIText? uiText, string textStringId, long[]? args)
	{
		if (uiText == null)
		{
			return;
		}
		uiText.Clear();
		if (args != null)
		{
			foreach (long num in args)
			{
				uiText.AddInt64Args(num);
			}
		}
		uiText.ShowTextNew(textStringId);
	}

	public void SetLocalTextNew(UUIText? uiText, string textStringId, string[]? args)
	{
		if (uiText == null)
		{
			return;
		}
		uiText.Clear();
		if (args != null)
		{
			foreach (string text in args)
			{
				uiText.AddStringArgs(text);
			}
		}
		uiText.ShowTextNew(textStringId);
	}

	public void SetLocalTextNew(UUIText? uiText, string textStringId, TableTextArgNew[]? args)
	{
		if (uiText == null)
		{
			return;
		}
		uiText.Clear();
		if (args != null)
		{
			foreach (TableTextArgNew tableTextArgNew in args)
			{
				uiText.AddFormatTableInfoNew(tableTextArgNew.TextKey);
			}
		}
		uiText.ShowTextNew(textStringId);
	}

	public void TrySetLocalTextNew(UUIText? uiText, string? textStringId, params IReadOnlyList<object?> args)
	{
		if (StringUtils.IsEmpty(textStringId))
		{
			if (uiText != null)
			{
				((UUIItem)uiText).SetUIActive(false);
			}
			return;
		}
		if (uiText != null)
		{
			((UUIItem)uiText).SetUIActive(true);
		}
		SetLocalTextNew(uiText, textStringId, args);
	}

	public void ReplaceWildCard(UUIText? uiText, EInputBindingType? bindingType = null)
	{
		if (uiText == null || !((UnrealObject)uiText).IsValid())
		{
			Log.Instance.Warn((ELogModule)168, (ELogAuthor)10, "替换富文本时，UiText已经失效", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (!uiText.GetRichText())
		{
			Log.Instance.Warn((ELogModule)168, (ELogAuthor)10, "替换富文本图标失败，因为此文本不是富文本", new ReadOnlySpan<(string, object)>(("uiText", (object)uiText.GetText())));
			return;
		}
		string text = uiText.GetText();
		string inString = ConvertToPcKeyIconRichText(text);
		inString = ConvertToGamepadKeyIconRichText(inString);
		inString = ConvertToActionIconRichText(inString, bindingType);
		inString = ConvertToDataTableSkillIconRichText(inString);
		inString = ConvertToSkillIconRichText(inString);
		inString = ConvertToToExploreIconRichText(inString);
		inString = ConvertToToPhantomIconRichText(inString);
		inString = ConvertToToPlatformIconRichText(inString);
		uiText.SetText(inString, true);
	}

	public string ConvertToPcKeyIconRichText(string inString)
	{
		MatchCollection matchCollection = pcKeyFormatRegex.Matches(inString);
		if (matchCollection.Count == 0)
		{
			return inString;
		}
		string text = inString;
		foreach (Match item in matchCollection)
		{
			string value = item.Value;
			text = ReplacePcKey(text, value, ParseWildCardToId(value, pcKeyIdFormatRegex).Value);
		}
		return text;
	}

	public string ConvertToGamepadKeyIconRichText(string inString)
	{
		MatchCollection matchCollection = gamepadFormatRegex.Matches(inString);
		if (matchCollection.Count == 0)
		{
			return inString;
		}
		string text = inString;
		foreach (Match item in matchCollection)
		{
			string value = item.Value;
			text = ReplaceGamepadKey(text, value, ParseWildCardToId(value, gamepadIdFormatRegex).Value);
		}
		return text;
	}

	public string ConvertToActionIconRichText(string inString, EInputBindingType? bindingType = null)
	{
		MatchCollection matchCollection = actionFormatRegex.Matches(inString);
		if (matchCollection.Count == 0)
		{
			return inString;
		}
		string text = inString;
		foreach (Match item in matchCollection)
		{
			string value = item.Value;
			int? value2 = ParseWildCardToId(value, actionIdFormatRegex);
			string replaceString = $"{{<{"ActionId="}{value2}>}}";
			text = ReplaceActionKey(text, replaceString, value2.Value, bindingType);
		}
		return text;
	}

	public string ConvertToDataTableSkillIconRichText(string inString)
	{
		MatchCollection matchCollection = dtSkillFormatRegex.Matches(inString);
		if (matchCollection.Count == 0)
		{
			return inString;
		}
		bool flag = Info.Instance.IsInTouch();
		string text = inString;
		foreach (Match item in matchCollection)
		{
			string value = item.Value;
			int? num = ParseWildCardToId(value, actionIdFormatRegex);
			if (!flag)
			{
				text = ReplaceActionKey(text, value, num.Value);
			}
		}
		return text;
	}

	public string ConvertToSkillIconRichText(string inString)
	{
		MatchCollection matchCollection = skillFormatRegex.Matches(inString);
		if (matchCollection.Count == 0)
		{
			return inString;
		}
		bool flag = Info.Instance.IsInTouch();
		string text = inString;
		foreach (Match item in matchCollection)
		{
			string value = item.Value;
			int? num = ParseWildCardToId(value, actionIdFormatRegex);
			int? num2 = ParseWildCardToId(value, skillIdFormatRegex);
			text = ((!flag) ? ReplaceActionKey(text, value, num.Value) : ReplaceSkillIcon(text, value, num2.Value));
		}
		return text;
	}

	public string ConvertToToExploreIconRichText(string inString)
	{
		MatchCollection matchCollection = exploreFormatRegex.Matches(inString);
		if (matchCollection.Count == 0)
		{
			return inString;
		}
		bool flag = Info.Instance.IsInTouch();
		string text = inString;
		foreach (Match item in matchCollection)
		{
			string value = item.Value;
			int? num = ParseWildCardToId(value, actionIdFormatRegex);
			int? num2 = ParseWildCardToId(value, exploreIdFormatRegex);
			text = ((!flag) ? ReplaceActionKey(text, value, num.Value) : ReplaceExploreIcon(text, value, num2.Value));
		}
		return text;
	}

	public string ConvertToToPhantomIconRichText(string inString)
	{
		MatchCollection matchCollection = phantomFormatRegex.Matches(inString);
		if (matchCollection.Count == 0)
		{
			return inString;
		}
		bool flag = Info.Instance.IsInTouch();
		string text = inString;
		foreach (Match item in matchCollection)
		{
			string value = item.Value;
			int? num = ParseWildCardToId(value, actionIdFormatRegex);
			int? num2 = ParseWildCardToId(value, phantomIdFormatRegex);
			text = ((!flag) ? ReplaceActionKey(text, value, num.Value) : ReplacePhantomIcon(text, value, num2.Value));
		}
		return text;
	}

	public string ConvertToToPlatformIconRichText(string inString)
	{
		MatchCollection matchCollection = iconFormatRegex.Matches(inString);
		if (matchCollection.Count == 0)
		{
			return inString;
		}
		string text = inString;
		foreach (Match item in matchCollection)
		{
			string value = item.Value;
			text = ReplacePlatformIcon(text, value, ParseWildCardToId(value, iconIdFormatRegex).Value);
		}
		return text;
	}

	private string? ReplacePcKey(string inString, string replaceString, int pcKeyId)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		Nullable pcKeyConfigById = InputSettingsConfig.Instance.GetPcKeyConfigById(pcKeyId);
		if (!pcKeyConfigById.HasValue)
		{
			Log.Instance.Warn((ELogModule)168, (ELogAuthor)10, "找不到对应Pc按键配置", new ReadOnlySpan<(string, object)>(("pcKeyId", (object)pcKeyId)));
			return null;
		}
		PcKey value = pcKeyConfigById.Value;
		string pcKeyIconPathByCurrentPlatform = InputKeyUtils.GetPcKeyIconPathByCurrentPlatform(value.KeyName);
		if (StringUtils.IsEmpty(pcKeyIconPathByCurrentPlatform))
		{
			Log.Instance.Warn((ELogModule)168, (ELogAuthor)10, "按键配置了空的图标路径", new ReadOnlySpan<(string, object)>(("pcKeyId", (object)pcKeyId)));
			return null;
		}
		string newValue = "<texture=" + pcKeyIconPathByCurrentPlatform + ">";
		return inString.Replace(replaceString, newValue);
	}

	private string? ReplaceGamepadKey(string inString, string replaceString, int gamepadKeyId)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		Nullable gamepadKeyConfigById = InputSettingsConfig.Instance.GetGamepadKeyConfigById(gamepadKeyId);
		if (!gamepadKeyConfigById.HasValue)
		{
			Log.Instance.Warn((ELogModule)168, (ELogAuthor)10, "找不到对应Gamepad按键配置", new ReadOnlySpan<(string, object)>(("gamepadKeyId", (object)gamepadKeyId)));
			return null;
		}
		GamepadKey value = gamepadKeyConfigById.Value;
		string keyIconPath = value.KeyIconPath;
		if (StringUtils.IsEmpty(keyIconPath))
		{
			Log.Instance.Warn((ELogModule)168, (ELogAuthor)10, "按键配置了空的图标路径", new ReadOnlySpan<(string, object)>(("gamepadKeyId", (object)gamepadKeyId)));
			return null;
		}
		string newValue = "<texture=" + keyIconPath + ">";
		return inString.Replace(replaceString, newValue);
	}

	private string? ReplaceSkillIcon(string inString, string replaceString, int skillId)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		Nullable skillConfigById = RoleSkillConfig.Instance.GetSkillConfigById(skillId);
		if (!skillConfigById.HasValue)
		{
			Log.Instance.Warn((ELogModule)168, (ELogAuthor)10, "找不到对应技能", new ReadOnlySpan<(string, object)>(("skillId", (object)skillId)));
			return null;
		}
		Skill value = skillConfigById.Value;
		string icon = value.Icon;
		string newValue = "<texture=" + icon + ">";
		if (StringUtils.IsEmpty(icon))
		{
			Log.Instance.Warn((ELogModule)168, (ELogAuthor)10, "技能配置了空的图标路径", new ReadOnlySpan<(string, object)>(("skillId", (object)skillId)));
			return null;
		}
		return inString.Replace(replaceString, newValue);
	}

	private string? ReplaceActionKey(string inString, string replaceString, int actionId, EInputBindingType? bindingType = null)
	{
		InputActionBinding actionBindingByConfigId = InputSettingsManager.Instance.GetActionBindingByConfigId(actionId);
		if (actionBindingByConfigId == null)
		{
			Log.Instance.Warn((ELogModule)168, (ELogAuthor)10, "找不到对应ActionBinding", new ReadOnlySpan<(string, object)>(("actionId", (object)actionId)));
			return null;
		}
		string actionName = actionBindingByConfigId.GetActionName();
		if (actionName == null || StringUtils.IsEmpty(actionName))
		{
			Log.Instance.Warn((ELogModule)168, (ELogAuthor)10, "ActionBinding没有对应的ActionName", new ReadOnlySpan<(string, object)>(("actionId", (object)actionId)));
			return null;
		}
		InputKeyDisplayData inputKeyDisplayData = new InputKeyDisplayData();
		if (!InputSettingsManager.Instance.GetActionKeyDisplayData(inputKeyDisplayData, actionName, bindingType))
		{
			Log.Instance.Warn((ELogModule)168, (ELogAuthor)10, "ActionName没有配置按键绑定", new ReadOnlySpan<(string, object)>(("actionName", (object)actionName)));
			return null;
		}
		string[] displayKeyIconPathList = inputKeyDisplayData.GetDisplayKeyIconPathList();
		if (displayKeyIconPathList == null || displayKeyIconPathList.Length == 0)
		{
			Log.Instance.Warn((ELogModule)168, (ELogAuthor)10, "ActionName没有配置图标路径", new ReadOnlySpan<(string, object)>(("actionName", (object)actionName)));
			return null;
		}
		string[] array = new string[displayKeyIconPathList.Length];
		for (int i = 0; i < displayKeyIconPathList.Length; i++)
		{
			string text = displayKeyIconPathList[i];
			if (StringUtils.IsEmpty(text))
			{
				Log.Instance.Warn((ELogModule)168, (ELogAuthor)10, "ActionName配置了空的图标路径", new ReadOnlySpan<(string, object)>(("actionName", (object)actionName)));
				return null;
			}
			array[i] = "<texture=" + text + ">";
		}
		return inString.Replace(replaceString, string.Join('+', array));
	}

	private string? ReplaceExploreIcon(string inString, string replaceString, int phantomSkillId)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		Nullable exploreDataBySkillId = RouletteModel.Instance.GetExploreDataBySkillId(phantomSkillId);
		if (!exploreDataBySkillId.HasValue)
		{
			Log.Instance.Warn((ELogModule)168, (ELogAuthor)10, "找不到对应探索幻象", new ReadOnlySpan<(string, object)>(("phantomId", (object)phantomSkillId)));
			return null;
		}
		ExploreTools value = exploreDataBySkillId.Value;
		string battleViewIcon = value.BattleViewIcon;
		if (StringUtils.IsEmpty(battleViewIcon))
		{
			Log.Instance.Warn((ELogModule)168, (ELogAuthor)10, "探索幻象图标路径为空", new ReadOnlySpan<(string, object)>(("phantomId", (object)phantomSkillId)));
			return null;
		}
		string newValue = "<texture=" + battleViewIcon + ">";
		return inString.Replace(replaceString, newValue);
	}

	private string? ReplacePhantomIcon(string inString, string replaceString, int phantomId)
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleInstance phantomInstanceByItemId = PhantomBattleModel.Instance.GetPhantomInstanceByItemId(phantomId);
		if (phantomInstanceByItemId == null)
		{
			Log.Instance.Warn((ELogModule)168, (ELogAuthor)10, "找不到对应战斗幻象", new ReadOnlySpan<(string, object)>(("phantomId", (object)phantomId)));
			return null;
		}
		Nullable phantomSkillInfoByLevel = phantomInstanceByItemId.GetPhantomSkillInfoByLevel();
		if (!phantomSkillInfoByLevel.HasValue)
		{
			Log.Instance.Warn((ELogModule)168, (ELogAuthor)10, "找不到对应战斗幻象技能", new ReadOnlySpan<(string, object)>(("phantomId", (object)phantomId)));
			return null;
		}
		PhantomSkill value = phantomSkillInfoByLevel.Value;
		string battleViewIcon = value.BattleViewIcon;
		if (StringUtils.IsEmpty(battleViewIcon))
		{
			Log.Instance.Warn((ELogModule)168, (ELogAuthor)10, "战斗幻象图标路径为空", new ReadOnlySpan<(string, object)>(("phantomId", (object)phantomId)));
			return null;
		}
		string newValue = "<texture=" + battleViewIcon + ">";
		return inString.Replace(replaceString, newValue);
	}

	private string? ReplacePlatformIcon(string inString, string replaceString, int iconId)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		Nullable platformIconConfig = InputSettingsConfig.Instance.GetPlatformIconConfig(iconId);
		if (!platformIconConfig.HasValue)
		{
			Log.Instance.Warn((ELogModule)168, (ELogAuthor)10, "找不到对应多端平台图标配置", new ReadOnlySpan<(string, object)>(("iconId", (object)iconId)));
			return null;
		}
		PlatformIcon value = platformIconConfig.Value;
		string text = value.IconPath;
		if (Info.Instance.IsInTouch())
		{
			value = platformIconConfig.Value;
			text = value.MobileIconPath;
		}
		if (StringUtils.IsEmpty(text))
		{
			Log.Instance.Warn((ELogModule)168, (ELogAuthor)10, "多端图标路径为空", new ReadOnlySpan<(string, object)>(("iconId", (object)iconId)));
			return null;
		}
		string newValue = "<texture=" + text + ">";
		return inString.Replace(replaceString, newValue);
	}

	private int? ParseWildCardToId(string inString, Regex regexp)
	{
		Match match = regexp.Match(inString);
		if (!match.Success)
		{
			return null;
		}
		return int.Parse(match.Value.Split('=')[1]);
	}

	public string GetActorFullPath(AActor? actor)
	{
		string empty = string.Empty;
		ULGUIBPLibrary.GetFullPathOfActor((UObject)(object)GlobalData.World, actor, ref empty);
		return empty;
	}

	public string ScreenShot(string path, bool bAddFilenameSuffix)
	{
		return UBlueprintPathsLibrary.ProjectUserDir() + path;
	}

	public void ResetShot()
	{
	}

	public void ClearAttachChildren(UUIItem item)
	{
		for (int num = ((USceneComponent)item).AttachChildren.Num() - 1; num >= 0; num--)
		{
			ULGUIBPLibrary.DeleteActor(((UActorComponent)((USceneComponent)item).AttachChildren.Get(num)).GetOwner(), true);
		}
	}

	public void LoadAndSetText(UUIText text, string content, string[] prefabs, Action<AActor[]> callback, string memoryTag = "js_undefined")
	{
		ClearAttachChildren((UUIItem)(object)text);
		LguiPrefabManager.Instance.LoadPrefabsAsync(prefabs, (UUIItem?)(object)text, (AActor?[] actors) =>
		{
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			if (((UnrealObject)text).IsValid())
			{
				AActor[] array = new AActor[actors.Length];
				for (int i = 0; i < actors.Length; i++)
				{
					AActor val = actors[i];
					UActorComponent obj = ((val != null) ? val.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass())) : null);
					UUIItem val2 = (UUIItem)(object)((obj is UUIItem) ? obj : null);
					if (val2 != null)
					{
						val2.SetPivot(FVector2D.ZeroVector);
						array[i] = val;
					}
				}
				text.SetText(content, true);
				callback?.Invoke(array);
			}
		}, memoryTag, (EResourceLoadPriority)100);
	}

	public void SetActorIsPermanent(AActor? actor, bool isPermanent, bool hasChild)
	{
		if (actor == null)
		{
			Log.Instance.Warn((ELogModule)168, (ELogAuthor)10, "无缝切换传入Actor异常,Actor为空", default(ReadOnlySpan<(string, object)>));
		}
		else if (!((UnrealObject)actor).IsValid())
		{
			Log.Instance.Warn((ELogModule)168, (ELogAuthor)10, "无缝切换传入Actor异常,Actor IsValid", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			UKuroStaticLibrary.SetActorPermanent(actor, isPermanent, hasChild);
		}
	}

	public AUIBaseActor? GetChildActorByHierarchyIndex(AUIBaseActor actor, int findHierarchyIndex = 0)
	{
		UUIItem uIItem = actor.GetUIItem();
		if (uIItem == null)
		{
			return null;
		}
		UUIItem attachUIChild = uIItem.GetAttachUIChild(findHierarchyIndex);
		AActor obj = ((attachUIChild != null) ? ((UActorComponent)attachUIChild).GetOwner() : null);
		return (AUIBaseActor?)(object)((obj is AUIBaseActor) ? obj : null);
	}

	public ULGUIComponentsRegistry? GetComponentsRegistry(AActor? findActor)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UActorComponent obj = ((findActor != null) ? findActor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIComponentsRegistry.StaticClass())) : null);
		return (ULGUIComponentsRegistry?)(object)((obj is ULGUIComponentsRegistry) ? obj : null);
	}

	public string GetRootActorMemoryTag(UUIItem? uiItem, string? memoryTag = null)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (memoryTag == null)
		{
			memoryTag = "js_undefined";
		}
		string text = memoryTag;
		if (ResourceSystem.Instance.IsMemoryTagOpen() && uiItem != null)
		{
			string text2 = ((object)ULGUIBPLibrary.GetRootActorMemoryTag(uiItem)/*cast due to constrained. prefix*/).ToString();
			if (!StringUtils.IsBlank(text2))
			{
				string[] array = text2.Split('.');
				if (array.Length != 0 && array[^1] == memoryTag)
				{
					text = text2;
				}
				else
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append(text2);
					stringBuilder.Append('.');
					stringBuilder.Append(memoryTag);
					text = stringBuilder.ToString();
				}
			}
		}
		return text.ToString();
	}

	public static void SetRootActorMemoryTag(AActor? actor, string memoryTag)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (actor != null && ResourceSystem.Instance.IsMemoryTagOpen())
		{
			AUIBaseActor val = (AUIBaseActor)(object)((actor is AUIBaseActor) ? actor : null);
			if (val != null)
			{
				Nullable dynamicFName = FNameUtil.GetDynamicFName(memoryTag);
				ULGUIBPLibrary.SetRootActorMemoryTag(val.GetUIItem(), dynamicFName.Value);
			}
		}
	}

	public void ConvertPointerPositionToLguiCenterPosition(FVector vector, Vector2D outVector)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		ULGUICanvasScaler canvasScaler = UiLayer.Instance.UiRootItem.GetCanvasScaler();
		if (canvasScaler != null)
		{
			float width = UiLayer.Instance.UiRootItem.GetWidth();
			float height = UiLayer.Instance.UiRootItem.GetHeight();
			outVector.Set((double)vector.X, (double)vector.Y);
			FVector2D val = outVector.ToUeVector2D(false);
			FVector2D val2 = canvasScaler.ConvertPositionFromViewportToLGUICanvas(ref val);
			outVector.FromUeVector2D((IVector2D)(object)val2);
			outVector.X = MathCommon.Clamp(outVector.X, 0.0, (double)width);
			outVector.Y = MathCommon.Clamp(outVector.Y, 0.0, (double)height);
			outVector.X -= (double)(width / 2f);
			outVector.Y -= (double)(height / 2f);
		}
	}

	public void ConvertPointerPositionToLguiCenterPosition(FVector2D vector, Vector2D outVector)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		ULGUICanvasScaler canvasScaler = UiLayer.Instance.UiRootItem.GetCanvasScaler();
		if (canvasScaler != null)
		{
			float width = UiLayer.Instance.UiRootItem.GetWidth();
			float height = UiLayer.Instance.UiRootItem.GetHeight();
			outVector.Set((double)vector.X, (double)vector.Y);
			FVector2D val = outVector.ToUeVector2D(false);
			FVector2D val2 = canvasScaler.ConvertPositionFromViewportToLGUICanvas(ref val);
			outVector.FromUeVector2D((IVector2D)(object)val2);
			outVector.X = MathCommon.Clamp(outVector.X, 0.0, (double)width);
			outVector.Y = MathCommon.Clamp(outVector.Y, 0.0, (double)height);
			outVector.X -= (double)(width / 2f);
			outVector.Y -= (double)(height / 2f);
		}
	}

	public FVector2D ConvertPointerPositionToLguiCenterPosition(FVector vector)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		UUIItem uiRootItem = UiLayer.Instance.UiRootItem;
		ULGUICanvasScaler canvasScaler = uiRootItem.GetCanvasScaler();
		if (canvasScaler == null)
		{
			return new FVector2D(float.NaN, float.NaN);
		}
		float width = uiRootItem.GetWidth();
		float height = uiRootItem.GetHeight();
		FVector2D val = new FVector2D(vector.X, vector.Y);
		FVector2D val2 = canvasScaler.ConvertPositionFromViewportToLGUICanvas(ref val);
		val2.X = MathCommon.Clamp(val2.X, 0f, width);
		val2.Y = MathCommon.Clamp(val2.Y, 0f, height);
		val2.X -= width / 2f;
		val2.Y -= height / 2f;
		return val2;
	}

	public void ConvertPointerPositionToLguiPosition(FVector vector, Vector2D outVector)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		ULGUICanvasScaler canvasScaler = UiLayer.Instance.UiRootItem.GetCanvasScaler();
		if (canvasScaler != null)
		{
			float width = UiLayer.Instance.UiRootItem.GetWidth();
			float height = UiLayer.Instance.UiRootItem.GetHeight();
			outVector.Set((double)vector.X, (double)vector.Y);
			FVector2D val = outVector.ToUeVector2D(false);
			FVector2D val2 = canvasScaler.ConvertPositionFromViewportToLGUICanvas(ref val);
			outVector.FromUeVector2D((IVector2D)(object)val2);
			outVector.X = MathCommon.Clamp(outVector.X, 0.0, (double)width);
			outVector.Y = MathCommon.Clamp(outVector.Y, 0.0, (double)height);
		}
	}

	public void ConvertPointerPositionToLguiPosition(FVector2D vector, Vector2D outVector)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		ULGUICanvasScaler canvasScaler = UiLayer.Instance.UiRootItem.GetCanvasScaler();
		if (canvasScaler != null)
		{
			float width = UiLayer.Instance.UiRootItem.GetWidth();
			float height = UiLayer.Instance.UiRootItem.GetHeight();
			outVector.Set((double)vector.X, (double)vector.Y);
			FVector2D val = outVector.ToUeVector2D(false);
			FVector2D val2 = canvasScaler.ConvertPositionFromViewportToLGUICanvas(ref val);
			outVector.FromUeVector2D((IVector2D)(object)val2);
			outVector.X = MathCommon.Clamp(outVector.X, 0.0, (double)width);
			outVector.Y = MathCommon.Clamp(outVector.Y, 0.0, (double)height);
		}
	}

	public void ConvertSceneActorPositionToLguiPosition(AActor actor, Vector outVector)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		ConvertWorldPositionToLguiPosition(actor.D_K2_GetActorLocation(), outVector);
	}

	public void ConvertWorldPositionToLguiPosition(FVectorDouble worldPosition, Vector outVector)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		ULGUICanvasScaler canvasScaler = UiLayer.Instance.UiRootItem.GetCanvasScaler();
		if (canvasScaler != null)
		{
			FVector2D val = default;
			if (UGameplayStatics.D_ProjectWorldToScreen((APlayerController)(object)Global.CharacterController, ref worldPosition, ref val, false))
			{
				FVector2D val2 = canvasScaler.ConvertPositionFromViewportToLGUICanvas(ref val);
				float width = UiLayer.Instance.UiRootItem.GetWidth();
				float height = UiLayer.Instance.UiRootItem.GetHeight();
				outVector.Set((double)(val2.X - width / 2f), 0.0, (double)(val2.Y - height / 2f));
			}
		}
	}

	public Vector GetAdaptiveTipsPosition(UUIItem clickItem, UUIItem tipsItem, float realWidth = 0f)
	{
		return GetAdaptiveTipsPositionByParam(clickItem, tipsItem, new AdaptiveTipsPositionParam
		{
			RealWidth = realWidth
		});
	}

	public Vector GetAdaptiveTipsPositionByParam(UUIItem clickItem, UUIItem tipsItem, AdaptiveTipsPositionParam? param = null)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		float num = param?.RealWidth ?? 0f;
		float num2 = param?.RealHeight ?? 0f;
		float num3 = param?.LeftOffset ?? 0f;
		float num4 = param?.TopOffset ?? 0f;
		float num5 = param?.RightOffset ?? 0f;
		float num6 = param?.BottomOffset ?? 0f;
		FVector uIWorldPosition = clickItem.GetUIWorldPosition();
		FVector uIWorldPosition2 = tipsItem.GetUIWorldPosition();
		float num7 = ((num == 0f) ? tipsItem.Width : num);
		float num8 = ((num2 == 0f) ? tipsItem.Height : num2);
		FVector2D viewportSize = UWidgetLayoutLibrary.GetViewportSize((UObject)(object)GlobalData.World);
		float viewportScale = UWidgetLayoutLibrary.GetViewportScale((UObject)(object)GlobalData.World);
		float num9 = viewportSize.X / viewportScale;
		float num10 = viewportSize.Y / viewportScale;
		float num11 = num9 / 2f;
		float num12 = num10 / 2f;
		float num13 = uIWorldPosition.X + clickItem.Width / 2f;
		float z = uIWorldPosition.Z;
		bool flag = num13 + num7 < num11;
		bool flag2 = z - num8 > 0f - num12 + 10f;
		float num14 = 0f;
		float num15 = 0f;
		num14 = ((!flag) ? (uIWorldPosition.X - clickItem.Width / 2f - num7 / 2f + num3) : (num13 + num7 / 2f + num5));
		num15 = ((!flag2) ? (0f - num12 + num8 + num6) : (z + num4));
		return Vector.Create((double)num14, (double)uIWorldPosition2.Y, (double)num15);
	}

	public static float AdaptFieldOfViewByViewport(float fov, float aspectRatio)
	{
		Vector2D viewportSize = UiLayer.Instance.GetViewportSize();
		float num = MathCommon.DegreeToRadian(fov);
		double num2 = viewportSize.X / viewportSize.Y;
		return MathCommon.RadianToDegree((float)(Math.Atan((double)aspectRatio / num2 * Math.Tan(num / 2f)) * 2.0));
	}

	public LTweenEase CoverEaseTypeToTweenEase(EEaseType easeType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected I4, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		return (int)easeType switch
		{
			1 => (LTweenEase)0, 
			2 => (LTweenEase)6, 
			3 => (LTweenEase)11, 
			4 => (LTweenEase)8, 
			0 => (LTweenEase)0, 
			_ => (LTweenEase)0, 
		};
	}

	public void SetTextureFillViewUV(UUITexture textureWidget, float widgetWidth, float widgetHeight, float viewWidth, float viewHeight)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		UTexture texture = ((UUITextureBase)textureWidget).GetTexture();
		UTexture2D val = (UTexture2D)(object)((texture is UTexture2D) ? texture : null);
		if (val == null)
		{
			return;
		}
		float num = val.Blueprint_GetSizeX();
		float num2 = val.Blueprint_GetSizeY();
		if (!(num <= 0f) && !(num2 <= 0f))
		{
			float num3 = Math.Max(viewWidth / num, viewHeight / num2);
			if (!(num3 <= 0f))
			{
				float num4 = widgetWidth / num3 / num;
				float num5 = widgetHeight / num3 / num2;
				textureWidget.SetUVRect(new FVector4((1f - num4) / 2f, (1f - num5) / 2f, num4, num5));
			}
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		LguiUtil? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static LguiUtil()
	{
		pcKeyFormatRegex = new Regex("{<PcKeyId=[0-9]+>}");
		gamepadFormatRegex = new Regex("{<GamepadKeyId=[0-9]+>}");
		actionFormatRegex = new Regex("{<ActionId=[0-9]+>}");
		skillFormatRegex = new Regex("{<ActionId=[0-9]+><SkillId=[0-9]+>}");
		dtSkillFormatRegex = new Regex("{<ActionId=[0-9]+><RoleId=[0-9]+><SkillId=[0-9]+>}");
		exploreFormatRegex = new Regex("{<ActionId=[0-9]+><ExploreId=[0-9]+>}");
		phantomFormatRegex = new Regex("{<ActionId=[0-9]+><PhantomId=[0-9]+>}");
		iconFormatRegex = new Regex("{<IconId=[0-9]+>}");
		pcKeyIdFormatRegex = new Regex("PcKeyId=[0-9]+");
		gamepadIdFormatRegex = new Regex("GamepadKeyId=[0-9]+");
		actionIdFormatRegex = new Regex("ActionId=[0-9]+");
		skillIdFormatRegex = new Regex("SkillId=[0-9]+");
		exploreIdFormatRegex = new Regex("ExploreId=[0-9]+");
		phantomIdFormatRegex = new Regex("PhantomId=[0-9]+");
		iconIdFormatRegex = new Regex("IconId=[0-9]+");
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
