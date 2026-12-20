using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFadeBackgroundImage : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFadeBackgroundType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFadeBackgroundType.Spine;
			}
			return (EFadeBackgroundType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string BackgroundImage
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

	public IFadeBackgroundFadeInEffect? FadeInEffect
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IFadeBackgroundFadeInEffect).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IFadeBackgroundFadeOutEffect? FadeOutEffect
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IFadeBackgroundFadeOutEffect).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static IFadeBackgroundImage GetRootAsIFadeBackgroundImage(ByteBuffer _bb)
	{
		return GetRootAsIFadeBackgroundImage(_bb, default);
	}

	public static IFadeBackgroundImage GetRootAsIFadeBackgroundImage(ByteBuffer _bb, IFadeBackgroundImage obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFadeBackgroundImage __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
