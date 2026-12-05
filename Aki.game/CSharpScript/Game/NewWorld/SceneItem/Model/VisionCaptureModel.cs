using System;
using System.Collections.Generic;

namespace CSharpScript.Game.NewWorld.SceneItem.Model;

[Model(0)]
public class VisionCaptureModel : ModelBase
{
	private Dictionary<int, int>? VisionCache;

	private Dictionary<int, int>? VisionFinishCache;

	private Dictionary<int, bool>? VisionEntityIdsCache;

	private static VisionCaptureModel? _Instance;

	public Dictionary<int, bool>? AllVisionEntityIds => VisionEntityIdsCache;

	public static VisionCaptureModel Instance => _Instance;

	protected override bool OnInit()
	{
		VisionCache = new Dictionary<int, int>();
		VisionFinishCache = new Dictionary<int, int>();
		VisionEntityIdsCache = new Dictionary<int, bool>();
		return true;
	}

	public void AddVisionCapture(int ownerId, int entityId)
	{
		if (ownerId != 0)
		{
			if (VisionCache.ContainsKey(ownerId))
			{
				Log.Instance.Warn((ELogModule)101, (ELogAuthor)7, "[VisionCaptureModel]重复添加收服声骸", new ReadOnlySpan<(string, object)>(("Capture Owner ID:", (object)ownerId)));
			}
			VisionCache[ownerId] = entityId;
		}
		VisionEntityIdsCache[entityId] = true;
	}

	public void AddVisionCaptureFinish(int ownerId, int entityId)
	{
		if (ownerId != 0)
		{
			VisionFinishCache[ownerId] = entityId;
		}
	}

	public void RemoveVisionCapture(int ownerId, int entityId = 0)
	{
		if (ownerId != 0)
		{
			VisionCache.Remove(ownerId);
			VisionFinishCache.Remove(ownerId);
		}
		VisionEntityIdsCache.Remove(entityId);
	}

	public int GetVisionCapture(int ownerId)
	{
		return VisionCache[ownerId];
	}

	public Dictionary<int, int> GetVisionFinish()
	{
		return VisionFinishCache;
	}

	protected override bool OnClear()
	{
		VisionCache = null;
		VisionFinishCache?.Clear();
		VisionFinishCache = null;
		VisionEntityIdsCache?.Clear();
		VisionEntityIdsCache = null;
		return true;
	}

	public static VisionCaptureModel GetOrCreateInstance()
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
		_Instance = new VisionCaptureModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static VisionCaptureModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
