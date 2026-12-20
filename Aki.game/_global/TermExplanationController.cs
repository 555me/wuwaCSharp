using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Aki.Config;
using CSharpScript.Core.Framework;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

[TickController(0)]
public class TermExplanationController : ControllerBase
{
	private const int POOL_CAPACITY = 5;

	private int RegistryId;

	private TermTextRegistryHandle? UsingHandle;

	private ETermExplanationGroup CurGroup;

	private readonly List<(ETermExplanationGroup, int)> GroupList = new List<(ETermExplanationGroup, int)>();

	private readonly Dictionary<ETermExplanationViewType, EUiViewName> Type2ViewName = new Dictionary<ETermExplanationViewType, EUiViewName>
	{
		{
			ETermExplanationViewType.Center,
			EUiViewName.TermExplanationCenterView
		},
		{
			ETermExplanationViewType.Side,
			EUiViewName.TermExplanationSideView
		}
	};

	private readonly Dictionary<int, TermTextRegistryHandle> RegistryMap = new Dictionary<int, TermTextRegistryHandle>();

	private readonly Pool<TermTextRegistryHandle> HandlePool = new Pool<TermTextRegistryHandle>(5, (Func<TermTextRegistryHandle>)(() => new TermTextRegistryHandle()), (Action<TermTextRegistryHandle>)((TermTextRegistryHandle handle) =>
	{
		handle.Clear();
	}));

	private static TermExplanationController? _Instance;

	protected override bool IsTickEvenPausedInternal => true;

	public static TermExplanationController Instance => _Instance;

	protected override bool OnInit()
	{
		EventSystem.Instance.Add(EEventName.OnTermExplanationViewClosed, (Action)OnTermExplanationViewClosed);
		EventSystem.Instance.Add(EEventName.OnTermExplanationViewBeforeStart, (Delegate)new Action<int>(OnTermExplanationViewBeforeStart));
		EventSystem.Instance.Add(EEventName.OnResetToBattleView, (Action)OnResetToBattleView);
		EventSystem.Instance.Add<IReadOnlyList<int>>(EEventName.OnTermExplanationRegisteredTextContentChange, OnTextChange);
		return true;
	}

	protected override bool OnClear()
	{
		foreach (KeyValuePair<int, TermTextRegistryHandle> item in RegistryMap)
		{
			HandlePool.Put(item.Value);
		}
		RegistryId = 0;
		UsingHandle = null;
		RegistryMap.Clear();
		HandlePool.Clear();
		GroupList.Clear();
		CurGroup = ETermExplanationGroup.Default;
		EventSystem.Instance.Remove(EEventName.OnTermExplanationViewClosed, (Action)OnTermExplanationViewClosed);
		EventSystem.Instance.Remove(EEventName.OnTermExplanationViewBeforeStart, (Delegate)new Action<int>(OnTermExplanationViewBeforeStart));
		EventSystem.Instance.Remove(EEventName.OnResetToBattleView, (Action)OnResetToBattleView);
		EventSystem.Instance.Remove(EEventName.OnTermExplanationRegisteredTextContentChange, (Delegate)new Action<IReadOnlyList<int>>(OnTextChange));
		return true;
	}

	protected override void OnTick(float delta)
	{
		bool flag = false;
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, TermTextRegistryHandle> item in RegistryMap)
		{
			TermTextRegistryHandle value = item.Value;
			if (value.UiText != null && ((UnrealObject)value.UiText).IsValid() && ((UUIItem)value.UiText).IsUIActiveInHierarchy())
			{
				if (value.LastText != value.UiText.text)
				{
					value.LastText = value.UiText.text;
					flag = true;
					list.Add(value.Id);
				}
				if (value.IsEnableStateDirty)
				{
					value.IsEnableStateDirty = false;
					flag = true;
					list.Add(value.Id);
				}
				if (!value.LastHierarchyActive)
				{
					value.LastHierarchyActive = true;
					flag = true;
					UseGroup(value.Group);
					list.Add(value.Id);
				}
			}
			UUIText? uiText = value.UiText;
			value.LastHierarchyActive = uiText != null && ((UUIItem)uiText).IsUIActiveInHierarchy();
		}
		if (flag)
		{
			EventSystem.Instance.Emit(EEventName.OnTermExplanationRegisteredTextContentChange, (IReadOnlyList<int>)list);
		}
	}

	public int RegisterTextHyperlinkByParam(ITermExplanationRegistryParam param)
	{
		return RegisterTextHyperlink(param.UiText, param.ViewType, param.ReportType, param.AttachDirection.HasValue ? param.AttachDirection.Value : ETermExplanationViewAttachDirection.None, param.AttachItem, param.OnDisableClick, param.CustomOffset, param.Group.HasValue ? param.Group.Value : ETermExplanationGroup.Default, param.Priority.HasValue ? param.Priority.Value : 0, (!param.Style.HasValue) ? ETermExplanationViewStyle.Default : param.Style.Value);
	}

	public int RegisterTextHyperlink(UUIText uiText, ETermExplanationViewType type, ETermExplanationReportType reportType, ETermExplanationViewAttachDirection attachDir = ETermExplanationViewAttachDirection.None, UUIItem? attachItem = null, Action? onDisableClick = null, (float, float)? customOffset = null, ETermExplanationGroup group = ETermExplanationGroup.Default, int priority = 0, ETermExplanationViewStyle style = ETermExplanationViewStyle.Default)
	{
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		if (GetIdByUiText(uiText) != 0)
		{
			Log.Instance.Warn((ELogModule)270, (ELogAuthor)75, "术语解释文本控件注册失败: 控件重复注册", default(ReadOnlySpan<(string, object)>));
			return 0;
		}
		OnAddGroup(group);
		if (CurGroup != group)
		{
			UseGroup(group);
		}
		TermTextRegistryHandle handle = HandlePool.Get() ?? HandlePool.Create();
		handle.SetUiText(uiText);
		handle.SetType(type);
		handle.OnDisableClick = onDisableClick;
		handle.AttachDir = attachDir;
		handle.AttachItem = (UUIItem?)(((object)attachItem) ?? ((object)uiText));
		handle.Group = group;
		handle.Priority = priority;
		handle.Style = style;
		handle.ReportType = reportType;
		if (customOffset.HasValue)
		{
			handle.Offset = customOffset.Value;
		}
		RegistryMap[++RegistryId] = handle;
		handle.Id = RegistryId;
		uiText.OnHyperLinkClickCallBack.Bind((Func<string, bool>)OnHyperLink);
		uiText.SetRichText(true);
		uiText.SetEnableHyperLinksHighlight(true);
		uiText.HyperLinksHoverColor = FColor.FromHex("FED93E4C");
		uiText.bFilterHyperLinks = false;
		AActor owner = ((UActorComponent)uiText).GetOwner();
		((AUIBaseActor)((owner is AUIBaseActor) ? owner : null)).OnPreDestroyed.Add((Action<AActor>)((AActor? _) =>
		{
			Log.Instance.Info((ELogModule)270, (ELogAuthor)75, "存在文本控件销毁前未解注册!", default(ReadOnlySpan<(string, object)>));
			UnRegisterTextHyperlink(uiText);
		}));
		EventSystem.Instance.Emit(EEventName.OnTermExplanationRegisteredTextContentChange, (IReadOnlyList<int>)new _003C_003Ez__ReadOnlySingleElementList<int>(handle.Id));
		return RegistryId;
		bool OnHyperLink(string hyperLinkId)
		{
			return OpenTermExplanationViewImp(handle, hyperLinkId);
		}
	}

	public void UnRegisterTextHyperlink(UUIText uiText)
	{
		int idByUiText = GetIdByUiText(uiText);
		if (idByUiText == 0)
		{
			Log.Instance.Info((ELogModule)270, (ELogAuthor)75, "解注册失败: 未注册的text控件", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			UnRegisterTextHyperlinkById(idByUiText);
		}
	}

	public void UnRegisterTextHyperlinkById(int id)
	{
		if (!RegistryMap.TryGetValue(id, out TermTextRegistryHandle value))
		{
			Log.Instance.Error((ELogModule)270, (ELogAuthor)75, "解注册失败: 不存在此id", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return;
		}
		OnRemoveGroup(value.Group);
		value.Clear();
		RegistryMap.Remove(id);
		HandlePool.Put(value);
	}

	public void SetEnableHyperLink(UUIText uiText, bool enable)
	{
		int idByUiText = GetIdByUiText(uiText);
		if (idByUiText == 0)
		{
			Log.Instance.Error((ELogModule)270, (ELogAuthor)75, "设置启禁用失败: 未注册的text控件", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			SetEnableHyperLinkById(idByUiText, enable);
		}
	}

	public void SetEnableHyperLinkById(int id, bool enable)
	{
		if (!RegistryMap.TryGetValue(id, out TermTextRegistryHandle value))
		{
			Log.Instance.Error((ELogModule)270, (ELogAuthor)75, "设置启禁用失败: 不存在此id", new ReadOnlySpan<(string, object)>(("id", (object)id)));
		}
		else if (value.Enable != enable)
		{
			value.SetEnable(enable);
		}
	}

	public bool OpenTermExplanationView(UUIText uiText)
	{
		int idByUiText = GetIdByUiText(uiText);
		if (idByUiText == 0)
		{
			Log.Instance.Error((ELogModule)270, (ELogAuthor)75, "术语解释打开失败: 未注册的text控件", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (!RegistryMap.TryGetValue(idByUiText, out TermTextRegistryHandle value))
		{
			Log.Instance.Error((ELogModule)270, (ELogAuthor)75, "术语解释打开失败: 不存在此id", new ReadOnlySpan<(string, object)>(("id", (object)idByUiText)));
			return false;
		}
		List<string> list = ParseText2HyperLinkList(uiText.text);
		if (list.Count == 0)
		{
			Log.Instance.Error((ELogModule)270, (ELogAuthor)75, "术语解释打开失败: 文本中无超链接", new ReadOnlySpan<(string, object)>(("id", (object)idByUiText)));
			return false;
		}
		return OpenTermExplanationViewImp(value, list[0]);
	}

	public void OpenTermExplanationViewDirectly()
	{
		List<string> list = new List<string>();
		TermTextRegistryHandle termTextRegistryHandle = null;
		foreach (TermTextRegistryHandle item in GetHandlesByGroup(CurGroup))
		{
			List<string> list2 = ParseText2HyperLinkList(item.UiText.text, unique: false);
			foreach (string item2 in list2)
			{
				list.Add(item2);
			}
			if (list2.Count > 0 && termTextRegistryHandle == null)
			{
				termTextRegistryHandle = item;
			}
		}
		if (list.Count == 0 || termTextRegistryHandle == null)
		{
			Log.Instance.Error((ELogModule)270, (ELogAuthor)75, "术语解释打开失败: 当前文本中无超链接", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (!termTextRegistryHandle.Enable)
		{
			Log.Instance.Error((ELogModule)270, (ELogAuthor)75, "术语解释打开失败: 当前文本术语功能已被手动设为失效", default(ReadOnlySpan<(string, object)>));
			return;
		}
		termTextRegistryHandle.NeedHighlight = false;
		if (termTextRegistryHandle.ReportType.HasValue)
		{
			ReportClickTermExplanation(termTextRegistryHandle.ReportType.Value);
		}
		UsingHandle = termTextRegistryHandle;
		TermExplanationViewParam param = new TermExplanationViewParam
		{
			HyperLinkList = new List<string>(new HashSet<string>(list))
		};
		EUiViewName termViewName = GetTermViewName(termTextRegistryHandle);
		EventSystem.Instance.Emit(EEventName.OnTermExplanationViewOpening, termTextRegistryHandle.Type);
		UiManager.Instance.OpenView(termViewName, param);
	}

	public bool HasAnyTermInCurrentTexts()
	{
		foreach (KeyValuePair<int, TermTextRegistryHandle> item in RegistryMap)
		{
			TermTextRegistryHandle value = item.Value;
			if (value.UiText != null && ((UnrealObject)value.UiText).IsValid() && ((UUIItem)value.UiText).IsUIActiveInHierarchy() && value.Enable && value.Group == CurGroup && ParseText2HyperLinkList(value.UiText.text).Count > 0)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsUiTextRegistered(UUIText uiText)
	{
		return GetIdByUiText(uiText) != 0;
	}

	private void OnAddGroup(ETermExplanationGroup inGroup)
	{
		int num = -1;
		for (int i = 0; i < GroupList.Count; i++)
		{
			if (GroupList[i].Item1 == inGroup)
			{
				num = i;
				break;
			}
		}
		if (num == -1)
		{
			GroupList.Add((inGroup, 1));
			return;
		}
		int item = GroupList[num].Item2 + 1;
		GroupList.RemoveAt(num);
		GroupList.Add((inGroup, item));
	}

	private void OnRemoveGroup(ETermExplanationGroup inGroup)
	{
		int num = -1;
		for (int i = 0; i < GroupList.Count; i++)
		{
			if (GroupList[i].Item1 == inGroup)
			{
				num = i;
				break;
			}
		}
		if (num == -1)
		{
			return;
		}
		int num2 = GroupList[num].Item2 - 1;
		if (num2 <= 0)
		{
			GroupList.RemoveAt(num);
			if (CurGroup == inGroup)
			{
				if (GroupList.Count == 0)
				{
					CurGroup = ETermExplanationGroup.Default;
				}
				else
				{
					UseGroup(GroupList[GroupList.Count - 1].Item1);
				}
			}
		}
		else
		{
			GroupList[num] = (GroupList[num].Item1, num2);
		}
	}

	private void UseGroup(ETermExplanationGroup inGroup)
	{
		int num = -1;
		for (int i = 0; i < GroupList.Count; i++)
		{
			if (GroupList[i].Item1 == inGroup)
			{
				num = i;
				break;
			}
		}
		if (num == -1)
		{
			Log.Instance.Warn((ELogModule)270, (ELogAuthor)75, "术语解释组不存在: ", new ReadOnlySpan<(string, object)>(("Group", (object)inGroup)));
			return;
		}
		CurGroup = inGroup;
		(ETermExplanationGroup, int) item = GroupList[num];
		GroupList.RemoveAt(num);
		GroupList.Add(item);
	}

	private List<TermTextRegistryHandle> GetHandlesByGroup(ETermExplanationGroup group, bool checkVisible = true)
	{
		List<TermTextRegistryHandle> list = new List<TermTextRegistryHandle>();
		foreach (KeyValuePair<int, TermTextRegistryHandle> item in RegistryMap)
		{
			TermTextRegistryHandle value = item.Value;
			if (value.Group == group && value.UiText != null && ((UnrealObject)value.UiText).IsValid() && (!checkVisible || ((UUIItem)value.UiText).IsUIActiveInHierarchy()))
			{
				list.Add(value);
			}
		}
		list.Sort((TermTextRegistryHandle a, TermTextRegistryHandle b) =>
		{
			int num = a.Priority - b.Priority;
			return (num == 0) ? (a.Id - b.Id) : num;
		});
		return list;
	}

	private int GetIdByUiText(UUIText uiText)
	{
		foreach (KeyValuePair<int, TermTextRegistryHandle> item in RegistryMap)
		{
			if (item.Value.UiText == uiText)
			{
				return item.Key;
			}
		}
		return 0;
	}

	private bool OpenTermExplanationViewImp(TermTextRegistryHandle handle, string hyperLinkId)
	{
		if (handle.ReportType.HasValue)
		{
			ReportClickTermExplanation(handle.ReportType.Value);
		}
		if (!handle.Enable)
		{
			if (handle.OnDisableClick != null)
			{
				handle.OnDisableClick();
			}
			return true;
		}
		if (!IsHyperLinkValid(hyperLinkId))
		{
			return true;
		}
		handle.NeedHighlight = true;
		UseGroup(handle.Group);
		UsingHandle = handle;
		EUiViewName termViewName = GetTermViewName(handle);
		List<string> list = new List<string>();
		foreach (TermTextRegistryHandle item in GetHandlesByGroup(CurGroup))
		{
			foreach (string item2 in ParseText2HyperLinkList(item.UiText.text, unique: false))
			{
				if (IsHyperLinkValid(item2))
				{
					list.Add(item2);
				}
			}
		}
		TermExplanationViewParam param = new TermExplanationViewParam
		{
			HyperLinkList = new List<string>(new HashSet<string>(list)),
			FocusedHyperLink = hyperLinkId
		};
		UiManager.Instance.OpenView(termViewName, param);
		EventSystem.Instance.Emit(EEventName.OnTermExplanationViewOpening, handle.Type);
		return true;
	}

	private List<string> ParseText2HyperLinkList(string text, bool unique = true)
	{
		MatchCollection matchCollection = new Regex("href\\s*=\\s*([\"]?)([^\"'\\s>]+)\\1", RegexOptions.IgnoreCase).Matches(text);
		List<string> list = new List<string>();
		foreach (Match item in matchCollection)
		{
			if (item.Groups.Count > 2 && item.Groups[2].Success)
			{
				list.Add(item.Groups[2].Value);
			}
		}
		if (!unique)
		{
			return list;
		}
		return new List<string>(new HashSet<string>(list));
	}

	private void OnViewOpen(TermTextRegistryHandle handle)
	{
		if (handle.AttachDir != ETermExplanationViewAttachDirection.None)
		{
			if (handle.Type == ETermExplanationViewType.Side)
			{
				HandleSideViewAttach(handle);
			}
			else if (handle.Type == ETermExplanationViewType.Center)
			{
				HandleCenterViewAttach(handle);
			}
			HandleOffset(handle);
		}
	}

	private bool IsHyperLinkValid(string hyperLink)
	{
		if (!int.TryParse(hyperLink, out var result))
		{
			Log.Instance.Error((ELogModule)270, (ELogAuthor)75, "超链接id无法转换为数字id", new ReadOnlySpan<(string, object)>(("Id", (object)hyperLink)));
			return false;
		}
		if (!ConfigTermConfigById.GetConfig(result, true).HasValue)
		{
			Log.Instance.Error((ELogModule)270, (ELogAuthor)75, "词条未在表s.术语中注册", new ReadOnlySpan<(string, object)>(("词条", (object)hyperLink)));
			return false;
		}
		return true;
	}

	private void HandleSideViewAttach(TermTextRegistryHandle handle)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		if (UiManager.Instance.GetView(handle.ViewId) is TermExplanationView termExplanationView)
		{
			if (handle.AttachDir != ETermExplanationViewAttachDirection.Left && handle.AttachDir != ETermExplanationViewAttachDirection.Right)
			{
				Log.Instance.Warn((ELogModule)270, (ELogAuthor)75, "界面吸附失败: 吸附方向与界面类型不匹配", default(ReadOnlySpan<(string, object)>));
				return;
			}
			int num = ((handle.AttachDir != ETermExplanationViewAttachDirection.Left) ? 1 : (-1));
			UUIItem tipItem = termExplanationView.GetTipItem();
			FVector lGUISpaceAbsolutePosition = tipItem.GetLGUISpaceAbsolutePosition();
			UUIItem attachItem = handle.AttachItem;
			float x = attachItem.GetLGUISpaceAbsolutePosition().X;
			float x2 = ((USceneComponent)attachItem).K2_GetComponentScale().X;
			float x3 = ((USceneComponent)tipItem).K2_GetComponentScale().X;
			float x4 = attachItem.GetPivot().X;
			x += (0.5f - x4) * attachItem.Width * x2;
			FVector val = new FVector(x + (float)num * (attachItem.Width * x2 + tipItem.Width * x3) / 2f, lGUISpaceAbsolutePosition.Y, lGUISpaceAbsolutePosition.Z);
			tipItem.SetLGUISpaceAbsolutePosition(ref val);
		}
	}

	private void HandleCenterViewAttach(TermTextRegistryHandle handle)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		if (UiManager.Instance.GetView(handle.ViewId) is TermExplanationView termExplanationView)
		{
			if (handle.AttachDir != ETermExplanationViewAttachDirection.Up && handle.AttachDir != ETermExplanationViewAttachDirection.Down)
			{
				Log.Instance.Warn((ELogModule)270, (ELogAuthor)75, "界面吸附失败: 吸附方向与界面类型不匹配", default(ReadOnlySpan<(string, object)>));
				return;
			}
			int num = ((handle.AttachDir == ETermExplanationViewAttachDirection.Up) ? 1 : (-1));
			UUIItem tipItem = termExplanationView.GetTipItem();
			UUIItem parentAsUIItem = tipItem.GetParentAsUIItem();
			FVector lGUISpaceAbsolutePosition = parentAsUIItem.GetLGUISpaceAbsolutePosition();
			UUIItem attachItem = handle.AttachItem;
			float y = attachItem.GetLGUISpaceAbsolutePosition().Y;
			float y2 = ((USceneComponent)attachItem).K2_GetComponentScale().Y;
			float y3 = ((USceneComponent)tipItem).K2_GetComponentScale().Y;
			float y4 = attachItem.GetPivot().Y;
			y += (0.5f - y4) * attachItem.Height * y2;
			FVector val = new FVector(lGUISpaceAbsolutePosition.X, y + (float)num * (attachItem.Height * y2 + tipItem.Height * y3) / 2f, lGUISpaceAbsolutePosition.Z);
			parentAsUIItem.SetLGUISpaceAbsolutePosition(ref val);
		}
	}

	private void HandleOffset(TermTextRegistryHandle handle)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (UiManager.Instance.GetView(handle.ViewId) is TermExplanationView termExplanationView)
		{
			UUIItem? tipItem = termExplanationView.GetTipItem();
			FVector lGUISpaceAbsolutePosition = tipItem.GetLGUISpaceAbsolutePosition();
			FVector val = new FVector(lGUISpaceAbsolutePosition.X + handle.Offset.Item1, lGUISpaceAbsolutePosition.Y + handle.Offset.Item2, lGUISpaceAbsolutePosition.Z);
			tipItem.SetLGUISpaceAbsolutePosition(ref val);
		}
	}

	private EUiViewName GetTermViewName(TermTextRegistryHandle handle)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		ETermExplanationViewType type = handle.Type;
		ETermExplanationViewStyle style = handle.Style;
		Nullable config = ConfigTermExplanationViewStyleById.GetConfig((int)style, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)270, (ELogAuthor)75, "术语解释风格化配置不存在: ", new ReadOnlySpan<(string, object)>(("id", (object)style)));
			return Type2ViewName[type];
		}
		TermExplanationViewStyle value = config.Value;
		return (EUiViewName)((type == ETermExplanationViewType.Center) ? value.CenterView : value.SideView);
	}

	private void ReportEnterViewWithTerms(ETermExplanationReportType type)
	{
		EnterViewWithTermsEvent enterViewWithTermsEvent = new EnterViewWithTermsEvent();
		enterViewWithTermsEvent.i_scene = (int)type;
		LogReportController.Instance.LogReport(enterViewWithTermsEvent);
	}

	private void ReportClickTermExplanation(ETermExplanationReportType type)
	{
		ClickTermExplanationEvent clickTermExplanationEvent = new ClickTermExplanationEvent();
		clickTermExplanationEvent.i_scene = (int)type;
		LogReportController.Instance.LogReport(clickTermExplanationEvent);
	}

	private void OnTextChange(IReadOnlyList<int> changeList)
	{
		foreach (int change in changeList)
		{
			if (RegistryMap.TryGetValue(change, out TermTextRegistryHandle value) && ParseText2HyperLinkList(value.UiText.text).Count > 0)
			{
				ReportEnterViewWithTerms(value.ReportType.Value);
			}
		}
	}

	private void OnTermExplanationViewClosed()
	{
		foreach (KeyValuePair<int, TermTextRegistryHandle> item in RegistryMap)
		{
			TermTextRegistryHandle value = item.Value;
			if (value.UiText != null && ((UnrealObject)value.UiText).IsValid())
			{
				value.UiText.SetHyperLinksHoverSpiteActive(false);
				value.UiText.SetEnableHyperLinksHighlight(true);
			}
		}
	}

	private void OnTermExplanationViewBeforeStart(int viewId)
	{
		if (UsingHandle == null)
		{
			return;
		}
		UsingHandle.ViewId = viewId;
		if (UsingHandle.NeedHighlight)
		{
			UUIText? uiText = UsingHandle.UiText;
			if (uiText != null)
			{
				uiText.SetEnableHyperLinksHighlight(false);
			}
			UUIText? uiText2 = UsingHandle.UiText;
			if (uiText2 != null)
			{
				uiText2.SetHyperLinksHoverSpiteActive(true);
			}
		}
		OnViewOpen(UsingHandle);
	}

	private void OnResetToBattleView()
	{
		UiManager.Instance.CloseView(EUiViewName.TermExplanationSideView);
		UiManager.Instance.CloseView(EUiViewName.TermExplanationCenterView);
		UiManager.Instance.CloseView(EUiViewName.FloroRanchTermExplanationCenterView);
	}

	public static TermExplanationController GetOrCreateInstance()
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
		_Instance = new TermExplanationController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static TermExplanationController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
