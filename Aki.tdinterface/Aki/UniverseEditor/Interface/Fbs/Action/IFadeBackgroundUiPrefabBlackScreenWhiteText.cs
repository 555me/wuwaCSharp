using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFadeBackgroundUiPrefabBlackScreenWhiteText : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFadeBackgroundUiPrefabType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFadeBackgroundUiPrefabType.BlackScreenWhiteText;
			}
			return (EFadeBackgroundUiPrefabType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EBlackScreenWhiteTextStartAnimName StartAnimName
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EBlackScreenWhiteTextStartAnimName.Start01;
			}
			return (EBlackScreenWhiteTextStartAnimName)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Text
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

	public string AudioEvent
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

	public static IFadeBackgroundUiPrefabBlackScreenWhiteText GetRootAsIFadeBackgroundUiPrefabBlackScreenWhiteText(ByteBuffer _bb)
	{
		return GetRootAsIFadeBackgroundUiPrefabBlackScreenWhiteText(_bb, default);
	}

	public static IFadeBackgroundUiPrefabBlackScreenWhiteText GetRootAsIFadeBackgroundUiPrefabBlackScreenWhiteText(ByteBuffer _bb, IFadeBackgroundUiPrefabBlackScreenWhiteText obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFadeBackgroundUiPrefabBlackScreenWhiteText __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
