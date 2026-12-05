using System;
using Aki.Config;
using CSharpScript.Game.Ui;

public class RoleLevelUpSuccessController : UiControllerBase
{
	private static RoleLevelUpSuccessController? _Instance;

	public static RoleLevelUpSuccessController Instance => _Instance;

	public void OpenSuccessAttributeView(ILevelUpSuccessAttributeData data, Action? finishCallback = null)
	{
		TOpenViewCallBack finishCallback2 = (bool success, int viewId) =>
		{
			finishCallback?.Invoke();
		};
		UiManager.Instance.OpenView(EUiViewName.RoleLevelUpSuccessAttributeView, data, finishCallback2);
	}

	public void OpenSuccessEffectView(ILevelUpSuccessEffectData? data = null, Action? finishCallback = null)
	{
		ILevelUpSuccessEffectData param = data ?? new LevelUpSuccessEffectData();
		TOpenViewCallBack finishCallback2 = (bool success, int viewId) =>
		{
			finishCallback?.Invoke();
		};
		UiManager.Instance.OpenView(EUiViewName.RoleLevelUpSuccessEffectView, param, finishCallback2);
	}

	public static IAttributeInfo ConvertsAttrListScrollDataToAttributeInfo(AttrListScrollData attrData)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		AttributeInfo attributeInfo = new AttributeInfo();
		Nullable propertyIndexInfo = PropertyIndexConfig.Instance.GetPropertyIndexInfo(attrData.Id);
		PropertyIndex value = propertyIndexInfo.Value;
		attributeInfo.Name = value.Name;
		value = propertyIndexInfo.Value;
		attributeInfo.IconPath = value.Icon;
		attributeInfo.ShowArrow = true;
		attributeInfo.PreText = AttributeModel.Instance.GetFormatAttributeValueString(attrData.Id, attrData.BaseValue, attrData.IsRatio);
		attributeInfo.CurText = AttributeModel.Instance.GetFormatAttributeValueString(attrData.Id, attrData.AddValue, attrData.IsRatio);
		return attributeInfo;
	}

	public static RoleLevelUpSuccessController GetOrCreateInstance()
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
		_Instance = new RoleLevelUpSuccessController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RoleLevelUpSuccessController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
