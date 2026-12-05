using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TNoiseRemovalBoarderUnion
{
	public TNoiseRemovalBoarder Type { get; set; }

	public object Value { get; set; }

	public TNoiseRemovalBoarderUnion()
	{
		Type = TNoiseRemovalBoarder.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public INoiseRemovalBoxBoarderT AsINoiseRemovalBoxBoarder()
	{
		return As<INoiseRemovalBoxBoarderT>();
	}

	public static TNoiseRemovalBoarderUnion FromINoiseRemovalBoxBoarder(INoiseRemovalBoxBoarderT _inoiseremovalboxboarder)
	{
		return new TNoiseRemovalBoarderUnion
		{
			Type = TNoiseRemovalBoarder.INoiseRemovalBoxBoarder,
			Value = _inoiseremovalboxboarder
		};
	}

	public INoiseRemovalSphereBoarderT AsINoiseRemovalSphereBoarder()
	{
		return As<INoiseRemovalSphereBoarderT>();
	}

	public static TNoiseRemovalBoarderUnion FromINoiseRemovalSphereBoarder(INoiseRemovalSphereBoarderT _inoiseremovalsphereboarder)
	{
		return new TNoiseRemovalBoarderUnion
		{
			Type = TNoiseRemovalBoarder.INoiseRemovalSphereBoarder,
			Value = _inoiseremovalsphereboarder
		};
	}

	public static int Pack(FlatBufferBuilder builder, TNoiseRemovalBoarderUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TNoiseRemovalBoarder.INoiseRemovalBoxBoarder => INoiseRemovalBoxBoarder.Pack(builder, _o.AsINoiseRemovalBoxBoarder()).Value, 
			TNoiseRemovalBoarder.INoiseRemovalSphereBoarder => INoiseRemovalSphereBoarder.Pack(builder, _o.AsINoiseRemovalSphereBoarder()).Value, 
			_ => 0, 
		};
	}
}
