using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFaceExpressionConfigData
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFaceExpressionConfigData Instance;

	private Aki.TDConfigMgr.Action.IFaceExpressionConfig _FaceExpressionCache;

	private bool _FaceExpressionInited;

	private Aki.TDConfigMgr.Action.IFaceExpressionConfig _MaleVariantCache;

	private bool _MaleVariantInited;

	public virtual int Id => Instance.Id;

	public virtual Aki.TDConfigMgr.Action.IFaceExpressionConfig FaceExpression
	{
		get
		{
			if (_FaceExpressionInited)
			{
				return _FaceExpressionCache;
			}
			_FaceExpressionInited = true;
			_FaceExpressionCache = ActionReadHelper.ReadIFaceExpressionConfigData_FaceExpression(Instance);
			return _FaceExpressionCache;
		}
	}

	public virtual Aki.TDConfigMgr.Action.IFaceExpressionConfig MaleVariant
	{
		get
		{
			if (_MaleVariantInited)
			{
				return _MaleVariantCache;
			}
			_MaleVariantInited = true;
			_MaleVariantCache = ActionReadHelper.ReadIFaceExpressionConfigData_MaleVariant(Instance);
			return _MaleVariantCache;
		}
	}

	public virtual bool? CloseAutoBlink
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.CloseAutoBlink;
		}
	}

	public static IFaceExpressionConfigData Create(Aki.UniverseEditor.Interface.Fbs.Action.IFaceExpressionConfigData? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFaceExpressionConfigData
		{
			Instance = instance.Value
		};
	}
}
