using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class GivebackOldHistoryRedisPb : IMessage<GivebackOldHistoryRedisPb>, IMessage, IEquatable<GivebackOldHistoryRedisPb>, IDeepCloneable<GivebackOldHistoryRedisPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int MaxContinueLoginFieldNumber = 1;

	private int maxContinueLogin_;

	public const int ContinueLoginEndAtVer3FieldNumber = 2;

	private int continueLoginEndAtVer3_;

	public const int OnlineTotalTimeFieldNumber = 3;

	private int onlineTotalTime_;

	public const int Role5StarGachaCountFieldNumber = 4;

	private int role5StarGachaCount_;

	public const int Weapon5StarGachaCountFieldNumber = 5;

	private int weapon5StarGachaCount_;

	public const int MainRoleActiveTimeFieldNumber = 6;

	private static readonly FieldCodec<GivebackMainRoleActiveTimePb> _repeated_mainRoleActiveTime_codec = FieldCodec.ForMessage<GivebackMainRoleActiveTimePb>(50u, GivebackMainRoleActiveTimePb.Parser);

	private readonly RepeatedField<GivebackMainRoleActiveTimePb> mainRoleActiveTime_ = new RepeatedField<GivebackMainRoleActiveTimePb>();

	public const int NormalItemHistoryRecordsFieldNumber = 7;

	private static readonly FieldCodec<GivebackNormalItemHistoryRecordPb> _repeated_normalItemHistoryRecords_codec = FieldCodec.ForMessage<GivebackNormalItemHistoryRecordPb>(58u, GivebackNormalItemHistoryRecordPb.Parser);

	private readonly RepeatedField<GivebackNormalItemHistoryRecordPb> normalItemHistoryRecords_ = new RepeatedField<GivebackNormalItemHistoryRecordPb>();

	public const int MainQuestFinishAtFieldNumber = 8;

	private static readonly Codec<int, long> _map_mainQuestFinishAt_codec = new Codec<int, long>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt64(16u, 0L), 66u);

	private readonly MapField<int, long> mainQuestFinishAt_ = new MapField<int, long>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxContinueLogin
	{
		get
		{
			return maxContinueLogin_;
		}
		set
		{
			maxContinueLogin_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ContinueLoginEndAtVer3
	{
		get
		{
			return continueLoginEndAtVer3_;
		}
		set
		{
			continueLoginEndAtVer3_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int OnlineTotalTime
	{
		get
		{
			return onlineTotalTime_;
		}
		set
		{
			onlineTotalTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Role5StarGachaCount
	{
		get
		{
			return role5StarGachaCount_;
		}
		set
		{
			role5StarGachaCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Weapon5StarGachaCount
	{
		get
		{
			return weapon5StarGachaCount_;
		}
		set
		{
			weapon5StarGachaCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GivebackMainRoleActiveTimePb> MainRoleActiveTime => mainRoleActiveTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GivebackNormalItemHistoryRecordPb> NormalItemHistoryRecords => normalItemHistoryRecords_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, long> MainQuestFinishAt => mainQuestFinishAt_;

	public static GivebackOldHistoryRedisPb Create()
	{
		return new GivebackOldHistoryRedisPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GivebackOldHistoryRedisPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GivebackOldHistoryRedisPb(GivebackOldHistoryRedisPb other)
		: this()
	{
		maxContinueLogin_ = other.maxContinueLogin_;
		continueLoginEndAtVer3_ = other.continueLoginEndAtVer3_;
		onlineTotalTime_ = other.onlineTotalTime_;
		role5StarGachaCount_ = other.role5StarGachaCount_;
		weapon5StarGachaCount_ = other.weapon5StarGachaCount_;
		mainRoleActiveTime_ = other.mainRoleActiveTime_.Clone();
		normalItemHistoryRecords_ = other.normalItemHistoryRecords_.Clone();
		mainQuestFinishAt_ = other.mainQuestFinishAt_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GivebackOldHistoryRedisPb Clone()
	{
		return new GivebackOldHistoryRedisPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GivebackOldHistoryRedisPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GivebackOldHistoryRedisPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (MaxContinueLogin != other.MaxContinueLogin)
		{
			return false;
		}
		if (ContinueLoginEndAtVer3 != other.ContinueLoginEndAtVer3)
		{
			return false;
		}
		if (OnlineTotalTime != other.OnlineTotalTime)
		{
			return false;
		}
		if (Role5StarGachaCount != other.Role5StarGachaCount)
		{
			return false;
		}
		if (Weapon5StarGachaCount != other.Weapon5StarGachaCount)
		{
			return false;
		}
		if (!mainRoleActiveTime_.Equals(other.mainRoleActiveTime_))
		{
			return false;
		}
		if (!normalItemHistoryRecords_.Equals(other.normalItemHistoryRecords_))
		{
			return false;
		}
		if (!MainQuestFinishAt.Equals(other.MainQuestFinishAt))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (MaxContinueLogin != 0)
		{
			num ^= MaxContinueLogin.GetHashCode();
		}
		if (ContinueLoginEndAtVer3 != 0)
		{
			num ^= ContinueLoginEndAtVer3.GetHashCode();
		}
		if (OnlineTotalTime != 0)
		{
			num ^= OnlineTotalTime.GetHashCode();
		}
		if (Role5StarGachaCount != 0)
		{
			num ^= Role5StarGachaCount.GetHashCode();
		}
		if (Weapon5StarGachaCount != 0)
		{
			num ^= Weapon5StarGachaCount.GetHashCode();
		}
		num ^= ((object)mainRoleActiveTime_).GetHashCode();
		num ^= ((object)normalItemHistoryRecords_).GetHashCode();
		num ^= ((object)MainQuestFinishAt).GetHashCode();
		if (_unknownFields != null)
		{
			num ^= ((object)_unknownFields).GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return GetType().Name;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream output)
	{
		output.WriteRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		if (MaxContinueLogin != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(MaxContinueLogin);
		}
		if (ContinueLoginEndAtVer3 != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(ContinueLoginEndAtVer3);
		}
		if (OnlineTotalTime != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(OnlineTotalTime);
		}
		if (Role5StarGachaCount != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(Role5StarGachaCount);
		}
		if (Weapon5StarGachaCount != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(Weapon5StarGachaCount);
		}
		mainRoleActiveTime_.WriteTo(ref output, _repeated_mainRoleActiveTime_codec);
		normalItemHistoryRecords_.WriteTo(ref output, _repeated_normalItemHistoryRecords_codec);
		mainQuestFinishAt_.WriteTo(ref output, _map_mainQuestFinishAt_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(ref output);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (MaxContinueLogin != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxContinueLogin);
		}
		if (ContinueLoginEndAtVer3 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ContinueLoginEndAtVer3);
		}
		if (OnlineTotalTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OnlineTotalTime);
		}
		if (Role5StarGachaCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Role5StarGachaCount);
		}
		if (Weapon5StarGachaCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Weapon5StarGachaCount);
		}
		num += mainRoleActiveTime_.CalculateSize(_repeated_mainRoleActiveTime_codec);
		num += normalItemHistoryRecords_.CalculateSize(_repeated_normalItemHistoryRecords_codec);
		num += mainQuestFinishAt_.CalculateSize(_map_mainQuestFinishAt_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GivebackOldHistoryRedisPb other)
	{
		if (other != null)
		{
			if (other.MaxContinueLogin != 0)
			{
				MaxContinueLogin = other.MaxContinueLogin;
			}
			if (other.ContinueLoginEndAtVer3 != 0)
			{
				ContinueLoginEndAtVer3 = other.ContinueLoginEndAtVer3;
			}
			if (other.OnlineTotalTime != 0)
			{
				OnlineTotalTime = other.OnlineTotalTime;
			}
			if (other.Role5StarGachaCount != 0)
			{
				Role5StarGachaCount = other.Role5StarGachaCount;
			}
			if (other.Weapon5StarGachaCount != 0)
			{
				Weapon5StarGachaCount = other.Weapon5StarGachaCount;
			}
			mainRoleActiveTime_.Add((IEnumerable<GivebackMainRoleActiveTimePb>)other.mainRoleActiveTime_);
			normalItemHistoryRecords_.Add((IEnumerable<GivebackNormalItemHistoryRecordPb>)other.normalItemHistoryRecords_);
			mainQuestFinishAt_.MergeFrom((IDictionary<int, long>)other.mainQuestFinishAt_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0 && (num & 7) != 4)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 8u:
				MaxContinueLogin = input.ReadInt32();
				break;
			case 16u:
				ContinueLoginEndAtVer3 = input.ReadInt32();
				break;
			case 24u:
				OnlineTotalTime = input.ReadInt32();
				break;
			case 32u:
				Role5StarGachaCount = input.ReadInt32();
				break;
			case 40u:
				Weapon5StarGachaCount = input.ReadInt32();
				break;
			case 50u:
				mainRoleActiveTime_.AddEntriesFrom(ref input, _repeated_mainRoleActiveTime_codec);
				break;
			case 58u:
				normalItemHistoryRecords_.AddEntriesFrom(ref input, _repeated_normalItemHistoryRecords_codec);
				break;
			case 66u:
				mainQuestFinishAt_.AddEntriesFrom(ref input, _map_mainQuestFinishAt_codec);
				break;
			}
		}
	}
}
