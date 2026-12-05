using CSharpScript.Launcher.Define.SimpleTabel;
using Google.FlatBuffers;

namespace CSharpScript.Launcher.Update.ResourceDiffUpdate.Config;

public class MapBlockInfoTable : TableReader<MapBlockInfoRow>
{
	protected override string GetTableName()
	{
		return "MapBlockInfo";
	}

	protected override string GetDbFile()
	{
		return "db_download.db";
	}

	protected override string GetIdString()
	{
		return "BlockId";
	}

	public override MapBlockInfoRow Parse(ByteBuffer byteBuffer)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		MapBlockInfoRow mapBlockInfoRow = new MapBlockInfoRow();
		int num = byteBuffer.GetInt(byteBuffer.Position) + byteBuffer.Position;
		Table val = new Table(num, byteBuffer);
		int num2 = 0;
		num2 = val.__offset(4);
		mapBlockInfoRow.BlockId = ((num2 != 0) ? byteBuffer.GetInt(num + num2) : 0);
		num2 = val.__offset(6);
		mapBlockInfoRow.MapId = ((num2 != 0) ? byteBuffer.GetInt(num + num2) : 0);
		num2 = val.__offset(8);
		mapBlockInfoRow.PackName = ((num2 != 0) ? (val.__string(num + num2) ?? "") : "");
		num2 = val.__offset(14);
		int num3 = ((num2 != 0) ? val.__vector_len(num2) : 0);
		for (int i = 0; i < num3; i++)
		{
			int num4 = val.__indirect(val.__vector(num2) + i * 4);
			Table val2 = new Table(num4, byteBuffer);
			int num5 = val2.__offset(4);
			int num6 = val2.__offset(6);
			int num7 = ((num5 != 0) ? byteBuffer.GetInt(num4 + num5) : 0);
			int num8 = ((num6 != 0) ? byteBuffer.GetInt(num4 + num6) : 0);
			mapBlockInfoRow.RegionBoxes.Add(new Vector2D(num7, num8));
		}
		return mapBlockInfoRow;
	}
}
