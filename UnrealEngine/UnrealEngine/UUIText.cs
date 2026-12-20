#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UIText")]
[UnrealStructLayout(3264, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 3264)]
public class UUIText : UUIBatchGeometryRenderable, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UIText";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_font;

	internal static int __PropertyOffset_text;

	internal static int __PropertyOffset_size;

	internal static int __PropertyOffset_spacePercentage;

	internal static int __PropertyOffset_space;

	internal static int __PropertyOffset_spacePadding;

	internal static int __PropertyOffset_outlineSize;

	internal static int __PropertyOffset_outlineColor;

	internal static int __PropertyOffset_glowSize;

	internal static int __PropertyOffset_glowColor;

	internal static int __PropertyOffset_hAlign;

	internal static int __PropertyOffset_overflowType;

	internal static int __PropertyOffset_verticalOverflowBestFitSwitch;

	internal static int __PropertyOffset_maxWidth;

	internal static int __PropertyOffset_maxHeight;

	internal static int __PropertyOffset_bMaxWidthLimited;

	internal static int __PropertyOffset_bMaxHeightLimited;

	internal static int __PropertyOffset_adjustWidth;

	internal static int __PropertyOffset_adjustHeight;

	internal static int __PropertyOffset_NeedCustomerLimitWidth;

	internal static int __PropertyOffset_CustomerLimitWidth;

	internal static int __PropertyOffset_bVerticalText;

	internal static int __PropertyOffset_bVerticalRightToLeft;

	internal static int __PropertyOffset_richText;

	internal static int __PropertyOffset_bApplyAlphaOnRichText;

	internal static int __PropertyOffset_bFilterAnoRichTag;

	internal static int __PropertyOffset_bBestFit;

	internal static int __PropertyOffset_bRichTextTextureBestFit;

	internal static int __PropertyOffset_bAlignCenter;

	internal static int __PropertyOffset_bIgnoreWordRules;

	internal static int __PropertyOffset_bAutoEllipsis;

	internal static int __PropertyOffset_bAutoEllipsisSplitWord;

	internal static int __PropertyOffset_BestFitMinSize;

	internal static int __PropertyOffset_bCalculateOutlineSize;

	internal static int __PropertyOffset_hyperlinks;

	private TArray<string>? _hyperlinks;

	internal static int __PropertyOffset_bFilterHyperLinks;

	internal static int __PropertyOffset_hyperLinksClickAreaRatio;

	internal static int __PropertyOffset_bEnableHyperLinksHighlight;

	internal static int __PropertyOffset_HyperLinksHoverColor;

	internal static int __PropertyOffset_bUseGradientUV2;

	internal static int __PropertyOffset_bOutlineAlphaIndependent;

	internal static int __PropertyOffset_bOutlineUV3SetOriginTextUV;

	internal static int __PropertyOffset_bUseUV1AsGlyphType;

	internal static int __PropertyOffset_bGlowAlphaInherit;

	internal static int __PropertyOffset_bGlowAlphaIndependent;

	internal static int __PropertyOffset_OnHyperLinkClickCallBack;

	private FLGUITextClickDelegate? _OnHyperLinkClickCallBack;

	internal static int __PropertyOffset_bEnableTextRenderSystemV2;

	internal static int __PropertyOffset_OnSelfLanguageChange;

	private FSelfLanguageChange? _OnSelfLanguageChange;

	internal static int __PropertyOffset_OnTextureAsyncLoaded;

	private FLGUITextAsyncLoadFinishedDelegate? _OnTextureAsyncLoaded;

	internal static int __PropertyOffset_TranslateId;

	internal static int __PropertyOffset_bGameRichText;

	public unsafe ULGUIFontData_BaseObject? font
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ULGUIFontData_BaseObject>((void**)(NativePtr + __PropertyOffset_font));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_font), value);
		}
	}

	public unsafe string text
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_text));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_text), value);
		}
	}

	public unsafe float size
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_size);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_size) = value;
		}
	}

	public unsafe FVector2D spacePercentage
	{
		get
		{
			return *(FVector2D*)(NativePtr + __PropertyOffset_spacePercentage);
		}
		set
		{
			*(FVector2D*)(NativePtr + __PropertyOffset_spacePercentage) = value;
		}
	}

	public unsafe FVector2D space
	{
		get
		{
			return *(FVector2D*)(NativePtr + __PropertyOffset_space);
		}
		set
		{
			*(FVector2D*)(NativePtr + __PropertyOffset_space) = value;
		}
	}

	public unsafe int spacePadding
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_spacePadding);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_spacePadding) = value;
		}
	}

	public unsafe int outlineSize
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_outlineSize);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_outlineSize) = value;
		}
	}

	public unsafe FColor outlineColor
	{
		get
		{
			return *(FColor*)(NativePtr + __PropertyOffset_outlineColor);
		}
		set
		{
			*(FColor*)(NativePtr + __PropertyOffset_outlineColor) = value;
		}
	}

	public unsafe short glowSize
	{
		get
		{
			return *(short*)(NativePtr + __PropertyOffset_glowSize);
		}
		set
		{
			*(short*)(NativePtr + __PropertyOffset_glowSize) = value;
		}
	}

	public unsafe FColor glowColor
	{
		get
		{
			return *(FColor*)(NativePtr + __PropertyOffset_glowColor);
		}
		set
		{
			*(FColor*)(NativePtr + __PropertyOffset_glowColor) = value;
		}
	}

	public unsafe UITextParagraphHorizontalAlign hAlign
	{
		get
		{
			return *(UITextParagraphHorizontalAlign*)(NativePtr + __PropertyOffset_hAlign);
		}
		set
		{
			*(UITextParagraphHorizontalAlign*)(NativePtr + __PropertyOffset_hAlign) = value;
		}
	}

	public unsafe UITextOverflowType overflowType
	{
		get
		{
			return *(UITextOverflowType*)(NativePtr + __PropertyOffset_overflowType);
		}
		set
		{
			*(UITextOverflowType*)(NativePtr + __PropertyOffset_overflowType) = value;
		}
	}

	public unsafe bool verticalOverflowBestFitSwitch
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_verticalOverflowBestFitSwitch);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_verticalOverflowBestFitSwitch) = value;
		}
	}

	public unsafe int maxWidth
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_maxWidth);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_maxWidth) = value;
		}
	}

	public unsafe int maxHeight
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_maxHeight);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_maxHeight) = value;
		}
	}

	public unsafe bool bMaxWidthLimited
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bMaxWidthLimited);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bMaxWidthLimited) = value;
		}
	}

	public unsafe bool bMaxHeightLimited
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bMaxHeightLimited);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bMaxHeightLimited) = value;
		}
	}

	public unsafe bool adjustWidth
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_adjustWidth);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_adjustWidth) = value;
		}
	}

	public unsafe bool adjustHeight
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_adjustHeight);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_adjustHeight) = value;
		}
	}

	public unsafe bool NeedCustomerLimitWidth
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_NeedCustomerLimitWidth);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_NeedCustomerLimitWidth) = value;
		}
	}

	public unsafe float CustomerLimitWidth
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CustomerLimitWidth);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CustomerLimitWidth) = value;
		}
	}

	public unsafe bool bVerticalText
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bVerticalText);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bVerticalText) = value;
		}
	}

	public unsafe bool bVerticalRightToLeft
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bVerticalRightToLeft);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bVerticalRightToLeft) = value;
		}
	}

	public unsafe bool richText
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_richText);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_richText) = value;
		}
	}

	public unsafe bool bApplyAlphaOnRichText
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bApplyAlphaOnRichText);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bApplyAlphaOnRichText) = value;
		}
	}

	public unsafe bool bFilterAnoRichTag
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bFilterAnoRichTag);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bFilterAnoRichTag) = value;
		}
	}

	public unsafe bool bBestFit
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bBestFit);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bBestFit) = value;
		}
	}

	public unsafe bool bRichTextTextureBestFit
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bRichTextTextureBestFit);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bRichTextTextureBestFit) = value;
		}
	}

	public unsafe bool bAlignCenter
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bAlignCenter);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bAlignCenter) = value;
		}
	}

	public unsafe bool bIgnoreWordRules
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIgnoreWordRules);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIgnoreWordRules) = value;
		}
	}

	public unsafe bool bAutoEllipsis
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bAutoEllipsis);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bAutoEllipsis) = value;
		}
	}

	public unsafe bool bAutoEllipsisSplitWord
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bAutoEllipsisSplitWord);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bAutoEllipsisSplitWord) = value;
		}
	}

	public unsafe int BestFitMinSize
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_BestFitMinSize);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_BestFitMinSize) = value;
		}
	}

	public unsafe bool bCalculateOutlineSize
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bCalculateOutlineSize);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bCalculateOutlineSize) = value;
		}
	}

	public TArray<string> hyperlinks
	{
		get
		{
			FastCheckIsValid();
			return _hyperlinks ?? (_hyperlinks = new TArray<string>(NativePtr + __PropertyOffset_hyperlinks, this));
		}
		set
		{
			hyperlinks.CopyAssign(value);
		}
	}

	public unsafe bool bFilterHyperLinks
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bFilterHyperLinks);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bFilterHyperLinks) = value;
		}
	}

	public unsafe float hyperLinksClickAreaRatio
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_hyperLinksClickAreaRatio);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_hyperLinksClickAreaRatio) = value;
		}
	}

	public unsafe bool bEnableHyperLinksHighlight
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnableHyperLinksHighlight);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnableHyperLinksHighlight) = value;
		}
	}

	public unsafe FColor HyperLinksHoverColor
	{
		get
		{
			return *(FColor*)(NativePtr + __PropertyOffset_HyperLinksHoverColor);
		}
		set
		{
			*(FColor*)(NativePtr + __PropertyOffset_HyperLinksHoverColor) = value;
		}
	}

	public unsafe bool bUseGradientUV2
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseGradientUV2);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseGradientUV2) = value;
		}
	}

	public unsafe bool bOutlineAlphaIndependent
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOutlineAlphaIndependent);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOutlineAlphaIndependent) = value;
		}
	}

	public unsafe bool bOutlineUV3SetOriginTextUV
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOutlineUV3SetOriginTextUV);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOutlineUV3SetOriginTextUV) = value;
		}
	}

	public unsafe bool bUseUV1AsGlyphType
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseUV1AsGlyphType);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseUV1AsGlyphType) = value;
		}
	}

	public unsafe bool bGlowAlphaInherit
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bGlowAlphaInherit);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bGlowAlphaInherit) = value;
		}
	}

	public unsafe bool bGlowAlphaIndependent
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bGlowAlphaIndependent);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bGlowAlphaIndependent) = value;
		}
	}

	public FLGUITextClickDelegate OnHyperLinkClickCallBack
	{
		get
		{
			FastCheckIsValid();
			return _OnHyperLinkClickCallBack ?? (_OnHyperLinkClickCallBack = new FLGUITextClickDelegate(NativePtr + __PropertyOffset_OnHyperLinkClickCallBack, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnHyperLinkClickCallBack, value?.NativePtr ?? 0);
		}
	}

	public unsafe bool bEnableTextRenderSystemV2
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnableTextRenderSystemV2);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnableTextRenderSystemV2) = value;
		}
	}

	public FSelfLanguageChange OnSelfLanguageChange
	{
		get
		{
			FastCheckIsValid();
			return _OnSelfLanguageChange ?? (_OnSelfLanguageChange = new FSelfLanguageChange(NativePtr + __PropertyOffset_OnSelfLanguageChange, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnSelfLanguageChange, value?.NativePtr ?? 0);
		}
	}

	public FLGUITextAsyncLoadFinishedDelegate OnTextureAsyncLoaded
	{
		get
		{
			FastCheckIsValid();
			return _OnTextureAsyncLoaded ?? (_OnTextureAsyncLoaded = new FLGUITextAsyncLoadFinishedDelegate(NativePtr + __PropertyOffset_OnTextureAsyncLoaded, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnTextureAsyncLoaded, value?.NativePtr ?? 0);
		}
	}

	public unsafe uint TranslateId
	{
		get
		{
			return *(uint*)(NativePtr + __PropertyOffset_TranslateId);
		}
		set
		{
			*(uint*)(NativePtr + __PropertyOffset_TranslateId) = value;
		}
	}

	public unsafe bool bGameRichText
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bGameRichText);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bGameRichText) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UUIText()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUIText(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe void ShowTextNew(string Key)
	{
		FString Key2 = FString.AllocTemp(Key);
		__ShowTextNew_Internal(NativePtr, in Key2);
		FString.NativeDestruct(&Key2);
	}

	public unsafe void ShowText(string ConfigTableName, int Key)
	{
		FString ConfigTableName2 = FString.AllocTemp(ConfigTableName);
		__ShowText_Internal(NativePtr, in ConfigTableName2, Key);
		FString.NativeDestruct(&ConfigTableName2);
	}

	public void SetVerticalText(bool newVerticalText)
	{
		__SetVerticalText_Internal(NativePtr, newVerticalText);
	}

	public void SetVerticalRightToLeft(bool newRightToLeft)
	{
		__SetVerticalRightToLeft_Internal(NativePtr, newRightToLeft);
	}

	public static void SetTsGameRichTextDelegate(in FTsGameRichTextDelegate? Delegate)
	{
		__SetTsGameRichTextDelegate_Internal(Delegate?.NativePtr ?? 0);
	}

	public static void SetTextTranslateDelegate(in FLGUITextTranslateDelegate? Delegate)
	{
		__SetTextTranslateDelegate_Internal(Delegate?.NativePtr ?? 0);
	}

	public unsafe void SetText(string newText, bool DisableTranslate = true)
	{
		FString newText2 = FString.AllocTemp(newText);
		__SetText_Internal(NativePtr, in newText2, DisableTranslate);
		FString.NativeDestruct(&newText2);
	}

	public void SetRichText(bool newRichText)
	{
		__SetRichText_Internal(NativePtr, newRichText);
	}

	public void SetParagraphHorizontalAlignment(UITextParagraphHorizontalAlign newHAlign)
	{
		__SetParagraphHorizontalAlignment_Internal(NativePtr, newHAlign);
	}

	public void SetOverflowType(UITextOverflowType newOverflowType)
	{
		__SetOverflowType_Internal(NativePtr, newOverflowType);
	}

	public void SetMaxWidth(int NewMaxWidth)
	{
		__SetMaxWidth_Internal(NativePtr, NewMaxWidth);
	}

	public void SetMaxHeight(int NewMaxHeight)
	{
		__SetMaxHeight_Internal(NativePtr, NewMaxHeight);
	}

	public static void SetLocalTextNewDelegate(in FLocalTextNewDelegate? Delegate)
	{
		__SetLocalTextNewDelegate_Internal(Delegate?.NativePtr ?? 0);
	}

	public static void SetLocalTextDelegate(in FLocalTextDelegate? Delegate)
	{
		__SetLocalTextDelegate_Internal(Delegate?.NativePtr ?? 0);
	}

	public void SetHyperLinksHoverSpiteActive(bool bActive)
	{
		__SetHyperLinksHoverSpiteActive_Internal(NativePtr, bActive);
	}

	public static void SetGmReplaceFontDelegate(in FLGUITextGmReplaceFontDelegate? Delegate)
	{
		__SetGmReplaceFontDelegate_Internal(Delegate?.NativePtr ?? 0);
	}

	public void SetGameRichText(bool value)
	{
		__SetGameRichText_Internal(NativePtr, value);
	}

	public void SetFontSpacePercentage(FVector2D newSpace)
	{
		__SetFontSpacePercentage_Internal(NativePtr, newSpace);
	}

	public void SetFontSpacePadding(int NewSpacePadding)
	{
		__SetFontSpacePadding_Internal(NativePtr, NewSpacePadding);
	}

	public void SetFontSpace(FVector2D newSpace)
	{
		__SetFontSpace_Internal(NativePtr, newSpace);
	}

	public void SetFontSize(float newSize)
	{
		__SetFontSize_Internal(NativePtr, newSize);
	}

	public void SetFontOutlineColor(FColor NewOutlineColor)
	{
		__SetFontOutlineColor_Internal(NativePtr, NewOutlineColor);
	}

	public void SetFont(ULGUIFontData_BaseObject? newFont)
	{
		__SetFont_Internal(NativePtr, newFont?.NativePtr ?? IntPtr.Zero);
	}

	public void SetFilterHyperLinks(bool bNewFilterHyperLinks)
	{
		__SetFilterHyperLinks_Internal(NativePtr, bNewFilterHyperLinks);
	}

	public void SetFilterAnoRichTag(bool bFilter)
	{
		__SetFilterAnoRichTag_Internal(NativePtr, bFilter);
	}

	public void SetEnableHyperLinksHighlight(bool bEnabled)
	{
		__SetEnableHyperLinksHighlight_Internal(NativePtr, bEnabled);
	}

	public void SetAdjustWidth(bool newAdjustWidth)
	{
		__SetAdjustWidth_Internal(NativePtr, newAdjustWidth);
	}

	public void SetAdjustHeight(bool newAdjustHeight)
	{
		__SetAdjustHeight_Internal(NativePtr, newAdjustHeight);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void OnTsLanguageChange();

	public bool IsFilterHyperLinks()
	{
		return __IsFilterHyperLinks_Internal(NativePtr);
	}

	public bool IsFilterAnoRichTag()
	{
		return __IsFilterAnoRichTag_Internal(NativePtr);
	}

	public bool IsEnableHyperLinksHighlight()
	{
		return __IsEnableHyperLinksHighlight_Internal(NativePtr);
	}

	public bool GetVerticalText()
	{
		return __GetVerticalText_Internal(NativePtr);
	}

	public bool GetVerticalRightToLeft()
	{
		return __GetVerticalRightToLeft_Internal(NativePtr);
	}

	public FVector2D GetTextRenderSize()
	{
		return __GetTextRenderSize_Internal(NativePtr);
	}

	public void GetTextLineNumArray(ref TArray<int>? OutArray)
	{
		__GetTextLineNumArray_Internal(NativePtr, (OutArray ?? new TArray<int>()).NativePtr);
	}

	public unsafe string GetText()
	{
		return FString.ToStringAndDeleteNativePtr(__GetText_Internal(NativePtr));
	}

	public float GetSize()
	{
		return __GetSize_Internal(NativePtr);
	}

	public bool GetRichText()
	{
		return __GetRichText_Internal(NativePtr);
	}

	public int GetRenderLineNum()
	{
		return __GetRenderLineNum_Internal(NativePtr);
	}

	public float GetRenderLineHeight(int LineIndex)
	{
		return __GetRenderLineHeight_Internal(NativePtr, LineIndex);
	}

	public int GetRenderLineCharNum(int index)
	{
		return __GetRenderLineCharNum_Internal(NativePtr, index);
	}

	public FVector2D GetRealSize()
	{
		return __GetRealSize_Internal(NativePtr);
	}

	public int GetRealFontSize()
	{
		return __GetRealFontSize_Internal(NativePtr);
	}

	public UITextOverflowType GetOverflowType()
	{
		return __GetOverflowType_Internal(NativePtr);
	}

	public int GetMaxWidth()
	{
		return __GetMaxWidth_Internal(NativePtr);
	}

	public int GetMaxHeight()
	{
		return __GetMaxHeight_Internal(NativePtr);
	}

	public TArray<string> GetHyperlinks()
	{
		return new TArray<string>(__GetHyperlinks_Internal(NativePtr), null);
	}

	public FVector2D GetFontSpacePercentage()
	{
		return __GetFontSpacePercentage_Internal(NativePtr);
	}

	public int GetFontSpacePadding()
	{
		return __GetFontSpacePadding_Internal(NativePtr);
	}

	public FVector2D GetFontSpaceFinal()
	{
		return __GetFontSpaceFinal_Internal(NativePtr);
	}

	public FVector2D GetFontSpace()
	{
		return __GetFontSpace_Internal(NativePtr);
	}

	public int GetFontOutlineSize()
	{
		return __GetFontOutlineSize_Internal(NativePtr);
	}

	public FColor GetFontOutlineColor()
	{
		return __GetFontOutlineColor_Internal(NativePtr);
	}

	public int GetFontGlowSize()
	{
		return __GetFontGlowSize_Internal(NativePtr);
	}

	public FColor GetFontGlowColor()
	{
		return __GetFontGlowColor_Internal(NativePtr);
	}

	public ULGUIFontData_BaseObject? GetFont()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULGUIFontData_BaseObject>(__GetFont_Internal(NativePtr));
	}

	public int GetDisplayCharLength()
	{
		return __GetDisplayCharLength_Internal(NativePtr);
	}

	public bool GetAutoEllipsisSplitWord()
	{
		return __GetAutoEllipsisSplitWord_Internal(NativePtr);
	}

	public bool GetAutoEllipsis()
	{
		return __GetAutoEllipsis_Internal(NativePtr);
	}

	public bool GetAlignCenter()
	{
		return __GetAlignCenter_Internal(NativePtr);
	}

	public bool GetAdjustWidth()
	{
		return __GetAdjustWidth_Internal(NativePtr);
	}

	public bool GetAdjustHeight()
	{
		return __GetAdjustHeight_Internal(NativePtr);
	}

	public void Clear()
	{
		__Clear_Internal(NativePtr);
	}

	public unsafe void AddStringArgs(string Value)
	{
		FString Value2 = FString.AllocTemp(Value);
		__AddStringArgs_Internal(NativePtr, in Value2);
		FString.NativeDestruct(&Value2);
	}

	public void AddIntArgs(int Value)
	{
		__AddIntArgs_Internal(NativePtr, Value);
	}

	public void AddInt64Args(long Value)
	{
		__AddInt64Args_Internal(NativePtr, Value);
	}

	public unsafe void AddFormatTableInfoNew(string Key)
	{
		FString Key2 = FString.AllocTemp(Key);
		__AddFormatTableInfoNew_Internal(NativePtr, in Key2);
		FString.NativeDestruct(&Key2);
	}

	public unsafe void AddFormatTableInfo(string ConfigTableName, int Key)
	{
		FString ConfigTableName2 = FString.AllocTemp(ConfigTableName);
		__AddFormatTableInfo_Internal(NativePtr, in ConfigTableName2, Key);
		FString.NativeDestruct(&ConfigTableName2);
	}

	public void AddFloatArgs(float Value)
	{
		__AddFloatArgs_Internal(NativePtr, Value);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ShowTextNew_Internal(nint @this, in FString Key);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ShowText_Internal(nint @this, in FString ConfigTableName, int Key);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetVerticalText_Internal(nint @this, bool newVerticalText);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetVerticalRightToLeft_Internal(nint @this, bool newRightToLeft);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTsGameRichTextDelegate_Internal(nint Delegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTextTranslateDelegate_Internal(nint Delegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetText_Internal(nint @this, in FString newText, bool DisableTranslate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetRichText_Internal(nint @this, bool newRichText);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetParagraphHorizontalAlignment_Internal(nint @this, UITextParagraphHorizontalAlign newHAlign);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetOverflowType_Internal(nint @this, UITextOverflowType newOverflowType);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMaxWidth_Internal(nint @this, int NewMaxWidth);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMaxHeight_Internal(nint @this, int NewMaxHeight);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLocalTextNewDelegate_Internal(nint Delegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLocalTextDelegate_Internal(nint Delegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetHyperLinksHoverSpiteActive_Internal(nint @this, bool bActive);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetGmReplaceFontDelegate_Internal(nint Delegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetGameRichText_Internal(nint @this, bool value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetFontSpacePercentage_Internal(nint @this, FVector2D newSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetFontSpacePadding_Internal(nint @this, int NewSpacePadding);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetFontSpace_Internal(nint @this, FVector2D newSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetFontSize_Internal(nint @this, float newSize);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetFontOutlineColor_Internal(nint @this, FColor NewOutlineColor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetFont_Internal(nint @this, nint newFont);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetFilterHyperLinks_Internal(nint @this, bool bNewFilterHyperLinks);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetFilterAnoRichTag_Internal(nint @this, bool bFilter);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetEnableHyperLinksHighlight_Internal(nint @this, bool bEnabled);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAdjustWidth_Internal(nint @this, bool newAdjustWidth);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAdjustHeight_Internal(nint @this, bool newAdjustHeight);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsFilterHyperLinks_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsFilterAnoRichTag_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsEnableHyperLinksHighlight_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetVerticalText_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetVerticalRightToLeft_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D __GetTextRenderSize_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetTextLineNumArray_Internal(nint @this, nint OutArray);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetText_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetSize_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetRichText_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetRenderLineNum_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetRenderLineHeight_Internal(nint @this, int LineIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetRenderLineCharNum_Internal(nint @this, int index);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D __GetRealSize_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetRealFontSize_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern UITextOverflowType __GetOverflowType_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetMaxWidth_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetMaxHeight_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetHyperlinks_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D __GetFontSpacePercentage_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetFontSpacePadding_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D __GetFontSpaceFinal_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D __GetFontSpace_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetFontOutlineSize_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FColor __GetFontOutlineColor_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetFontGlowSize_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FColor __GetFontGlowColor_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetFont_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetDisplayCharLength_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetAutoEllipsisSplitWord_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetAutoEllipsis_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetAlignCenter_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetAdjustWidth_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetAdjustHeight_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Clear_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddStringArgs_Internal(nint @this, in FString Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddIntArgs_Internal(nint @this, int Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddInt64Args_Internal(nint @this, long Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddFormatTableInfoNew_Internal(nint @this, in FString Key);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddFormatTableInfo_Internal(nint @this, in FString ConfigTableName, int Key);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddFloatArgs_Internal(nint @this, float Value);

	static UUIText()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UIText");
	}

	protected UUIText(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
