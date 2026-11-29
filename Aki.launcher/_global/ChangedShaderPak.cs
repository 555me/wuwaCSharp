using System.Collections.Generic;
using CSharpScript.Launcher.DiffPatch.Data;

public sealed class ChangedShaderPak
{
	public int ChunkId { get; }

	public string PakPath { get; }

	public int MountOrder { get; }

	public string? SourcePakPath { get; }

	public IReadOnlyList<ShaderTargetFile> RequiredFiles { get; }

	public ChangedShaderPak(int chunkId, PakFilePair pair, string? sourcePakPath = null)
	{
		ChunkId = chunkId;
		PakPath = pair.Pak.FilePath;
		MountOrder = pair.MountOrder;
		SourcePakPath = sourcePakPath;
		List<ShaderTargetFile> list = new List<ShaderTargetFile>
		{
			new ShaderTargetFile(pair.Pak)
		};
		if (pair.Sig != null)
		{
			list.Add(new ShaderTargetFile(pair.Sig));
		}
		if (pair.Utoc != null)
		{
			list.Add(new ShaderTargetFile(pair.Utoc));
		}
		if (pair.Ucas != null)
		{
			list.Add(new ShaderTargetFile(pair.Ucas));
		}
		RequiredFiles = list.AsReadOnly();
	}
}
