using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct GuideFocusNew : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int GuideId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string ViewName
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string DynamicTabName
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string Platform
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int MultiGuideBoxLength
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string GuideMarkName
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string GuideMarkNameForShow
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string HookName
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string HookNameForShow
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int ExtraParamLength
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string ExtraParamDesc
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string ContentDirection
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public bool ShowArrow
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string Content
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int ButtonLength
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int InputEnumsLength
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int LimitInputEnumsLength
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool ShowMouse
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool UseMask
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool TickGamepadNavigation
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool BlockUICallback
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool UseClick
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool ClickAnywhere
	{
		get
		{
			int num = __p.__offset(48);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int ClickAnywhereShowTime
	{
		get
		{
			int num = __p.__offset(50);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool EnableHover
	{
		get
		{
			int num = __p.__offset(52);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool EnableAllToggleState
	{
		get
		{
			int num = __p.__offset(54);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool ExpandClickArea
	{
		get
		{
			int num = __p.__offset(56);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool OnlyFrame
	{
		get
		{
			int num = __p.__offset(58);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool OnlyText
	{
		get
		{
			int num = __p.__offset(60);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int RoleHeadId
	{
		get
		{
			int num = __p.__offset(62);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string HeadImgPath
	{
		get
		{
			int num = __p.__offset(64);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int TextOffsetLength
	{
		get
		{
			int num = __p.__offset(66);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool TextInScreen
	{
		get
		{
			int num = __p.__offset(68);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool HideWhenOtherPopViewOccur
	{
		get
		{
			int num = __p.__offset(70);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool CheckShowByIsShowOrShowing
	{
		get
		{
			int num = __p.__offset(72);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static GuideFocusNew GetRootAsGuideFocusNew(ByteBuffer _bb)
	{
		return GetRootAsGuideFocusNew(_bb, default);
	}

	public static GuideFocusNew GetRootAsGuideFocusNew(ByteBuffer _bb, GuideFocusNew obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public GuideFocusNew __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetViewNameBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetViewNameArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDynamicTabNameBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetDynamicTabNameArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public Span<byte> GetPlatformBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetPlatformArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public string MultiGuideBox(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetGuideMarkNameBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetGuideMarkNameArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetGuideMarkNameForShowBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetGuideMarkNameForShowArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetHookNameBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetHookNameArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public Span<byte> GetHookNameForShowBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetHookNameForShowArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public string ExtraParam(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetExtraParamDescBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetExtraParamDescArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public Span<byte> GetContentDirectionBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetContentDirectionArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public Span<byte> GetContentBytes()
	{
		return __p.__vector_as_span<byte>(30, 1);
	}

	public byte[] GetContentArray()
	{
		return __p.__vector_as_array<byte>(30) ?? Array.Empty<byte>();
	}

	public string Button(int j)
	{
		int num = __p.__offset(32);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string InputEnums(int j)
	{
		int num = __p.__offset(34);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string LimitInputEnums(int j)
	{
		int num = __p.__offset(36);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetHeadImgPathBytes()
	{
		return __p.__vector_as_span<byte>(64, 1);
	}

	public byte[] GetHeadImgPathArray()
	{
		return __p.__vector_as_array<byte>(64) ?? Array.Empty<byte>();
	}

	public float TextOffset(int j)
	{
		int num = __p.__offset(66);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetTextOffsetBytes()
	{
		return __p.__vector_as_span<float>(66, 4);
	}

	public float[] GetTextOffsetArray()
	{
		return __p.__vector_as_array<float>(66) ?? Array.Empty<float>();
	}

	public string[] Button()
	{
		return ButtonIter().ToArray();
	}

	public IEnumerable<string> ButtonIter()
	{
		int length = ButtonLength;
		for (int i = 0; i < length; i++)
		{
			string text = Button(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] ExtraParam()
	{
		return ExtraParamIter().ToArray();
	}

	public IEnumerable<string> ExtraParamIter()
	{
		int length = ExtraParamLength;
		for (int i = 0; i < length; i++)
		{
			string text = ExtraParam(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] InputEnums()
	{
		return InputEnumsIter().ToArray();
	}

	public IEnumerable<string> InputEnumsIter()
	{
		int length = InputEnumsLength;
		for (int i = 0; i < length; i++)
		{
			string text = InputEnums(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] LimitInputEnums()
	{
		return LimitInputEnumsIter().ToArray();
	}

	public IEnumerable<string> LimitInputEnumsIter()
	{
		int length = LimitInputEnumsLength;
		for (int i = 0; i < length; i++)
		{
			string text = LimitInputEnums(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] MultiGuideBox()
	{
		return MultiGuideBoxIter().ToArray();
	}

	public IEnumerable<string> MultiGuideBoxIter()
	{
		int length = MultiGuideBoxLength;
		for (int i = 0; i < length; i++)
		{
			string text = MultiGuideBox(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public float[] TextOffset()
	{
		return GetTextOffsetArray();
	}

	public IEnumerable<float> TextOffsetIter()
	{
		int length = TextOffsetLength;
		for (int i = 0; i < length; i++)
		{
			yield return TextOffset(i);
		}
	}
}
