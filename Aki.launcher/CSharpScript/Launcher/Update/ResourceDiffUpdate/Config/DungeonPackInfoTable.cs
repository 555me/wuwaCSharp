using System.Collections.Generic;
using CSharpScript.Launcher.Define.SimpleTabel;
using Google.FlatBuffers;

namespace CSharpScript.Launcher.Update.ResourceDiffUpdate.Config;

public class DungeonPackInfoTable : TableReader<DungeonPackInfoRow>
{
	protected override string GetTableName()
	{
		return "DungeonPackInfo";
	}

	protected override string GetDbFile()
	{
		return "db_dungeonpackinfo.db";
	}

	protected override string GetIdString()
	{
		return "DungeonId";
	}

	public override DungeonPackInfoRow Parse(ByteBuffer byteBuffer)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		DungeonPackInfoRow dungeonPackInfoRow = new DungeonPackInfoRow();
		int num = byteBuffer.GetInt(byteBuffer.Position) + byteBuffer.Position;
		Table val = new Table(num, byteBuffer);
		int num2 = 0;
		num2 = val.__offset(4);
		dungeonPackInfoRow.DungeonId = ((num2 != 0) ? byteBuffer.GetInt(num + num2) : 0);
		num2 = val.__offset(6);
		dungeonPackInfoRow.Umap = ((num2 != 0) ? (val.__string(num + num2) ?? "") : "");
		dungeonPackInfoRow.OwnerBlockIds = new List<int>(TableReaderUtil.ReadArray(8, byteBuffer, num, (ByteBuffer bb, int pos) => bb.GetInt(pos)));
		num2 = val.__offset(10);
		dungeonPackInfoRow.BlockPakName = ((num2 != 0) ? (val.__string(num + num2) ?? "") : "");
		dungeonPackInfoRow.ReachableBlockIds = new List<int>(TableReaderUtil.ReadArray(12, byteBuffer, num, (ByteBuffer bb, int pos) => bb.GetInt(pos)));
		return dungeonPackInfoRow;
	}
}
