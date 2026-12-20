using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITalkItemStyleSceneUiSubtitle : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETalkItemStyle Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETalkItemStyle.InnerVoice;
			}
			return (ETalkItemStyle)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TSceneUiSubtitleStyle StyleType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TSceneUiSubtitleStyle.NONE;
			}
			return (TSceneUiSubtitleStyle)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ITalkItemStyleSceneUiSubtitle GetRootAsITalkItemStyleSceneUiSubtitle(ByteBuffer _bb)
	{
		return GetRootAsITalkItemStyleSceneUiSubtitle(_bb, default);
	}

	public static ITalkItemStyleSceneUiSubtitle GetRootAsITalkItemStyleSceneUiSubtitle(ByteBuffer _bb, ITalkItemStyleSceneUiSubtitle obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITalkItemStyleSceneUiSubtitle __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Style<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ISceneUiSubtitleAppear StyleAsISceneUiSubtitleAppear()
	{
		return this.Style<ISceneUiSubtitleAppear>().Value;
	}

	public ISceneUiSubtitleScatter StyleAsISceneUiSubtitleScatter()
	{
		return this.Style<ISceneUiSubtitleScatter>().Value;
	}
}
