using System.Collections.Generic;

public class UiMotorDataComponent : UiModelComponentBase
{
	private int SkinIdInternal;

	private List<int> StickerIdListInternal = new List<int>();

	private int FrameIdInternal;

	private List<int> DecorateIdListInternal = new List<int>();

	private int RoleIdInternal;

	private int RoleSkinIdInternal;

	private string AnimPathInternal = "";

	private int LoadSeqInternal;

	private int RequestedFrameIdInternal;

	public int NextLoadSeq()
	{
		return ++LoadSeqInternal;
	}

	public int GetLoadSeq()
	{
		return LoadSeqInternal;
	}

	public void SetRequestedFrameId(int frameId)
	{
		RequestedFrameIdInternal = frameId;
	}

	public int GetRequestedFrameId()
	{
		return RequestedFrameIdInternal;
	}

	public int GetSkinId()
	{
		return SkinIdInternal;
	}

	public int GetFrameId()
	{
		return FrameIdInternal;
	}

	public List<int> GetStickerIdList()
	{
		return StickerIdListInternal;
	}

	public List<int> GetDecorateIdList()
	{
		return DecorateIdListInternal;
	}

	public void SetSkinId(int skinId)
	{
		SkinIdInternal = skinId;
	}

	public void SetFrameId(int frameId)
	{
		FrameIdInternal = frameId;
	}

	public void SetStickerIdList(List<int> stickerIdList)
	{
		StickerIdListInternal = stickerIdList;
	}

	public void SetDecorateIdList(List<int> decorateIdList)
	{
		DecorateIdListInternal = decorateIdList;
	}

	public void SetDecorationId(int partId, int decorationId)
	{
		int num = partId - 1;
		while (DecorateIdListInternal.Count <= num)
		{
			DecorateIdListInternal.Add(0);
		}
		DecorateIdListInternal[num] = decorationId;
	}

	public bool IsSameDecorationId(int partId, int decorationId)
	{
		int num = partId - 1;
		if (num < 0 || num >= DecorateIdListInternal.Count)
		{
			return false;
		}
		return DecorateIdListInternal[num] == decorationId;
	}

	public void SetRoleData(int roleId, int skinId, string? animPath = null)
	{
		RoleIdInternal = roleId;
		RoleSkinIdInternal = skinId;
		AnimPathInternal = animPath ?? string.Empty;
	}

	public int GetRoleId()
	{
		return RoleIdInternal;
	}

	public int GetRoleSkinId()
	{
		return RoleSkinIdInternal;
	}

	public string GetAnimPath()
	{
		return AnimPathInternal;
	}
}
