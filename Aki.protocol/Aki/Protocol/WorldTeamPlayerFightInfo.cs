using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class WorldTeamPlayerFightInfo : IMessage<WorldTeamPlayerFightInfo>, IMessage, IEquatable<WorldTeamPlayerFightInfo>, IDeepCloneable<WorldTeamPlayerFightInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CurRoleIdFieldNumber = 2;

	private int curRoleId_;

	public const int RoleInfosFieldNumber = 3;

	private static readonly FieldCodec<WorldTeamRoleInfo> _repeated_roleInfos_codec = FieldCodec.ForMessage<WorldTeamRoleInfo>(26u, WorldTeamRoleInfo.Parser);

	private readonly RepeatedField<WorldTeamRoleInfo> roleInfos_ = new RepeatedField<WorldTeamRoleInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurRoleId
	{
		get
		{
			return curRoleId_;
		}
		set
		{
			curRoleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<WorldTeamRoleInfo> RoleInfos => roleInfos_;

	public static WorldTeamPlayerFightInfo Create()
	{
		return new WorldTeamPlayerFightInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WorldTeamPlayerFightInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WorldTeamPlayerFightInfo(WorldTeamPlayerFightInfo other)
		: this()
	{
		curRoleId_ = other.curRoleId_;
		roleInfos_ = other.roleInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WorldTeamPlayerFightInfo Clone()
	{
		return new WorldTeamPlayerFightInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as WorldTeamPlayerFightInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(WorldTeamPlayerFightInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CurRoleId != other.CurRoleId)
		{
			return false;
		}
		if (!roleInfos_.Equals(other.roleInfos_))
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
		if (CurRoleId != 0)
		{
			num ^= CurRoleId.GetHashCode();
		}
		num ^= ((object)roleInfos_).GetHashCode();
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
		if (CurRoleId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(CurRoleId);
		}
		roleInfos_.WriteTo(ref output, _repeated_roleInfos_codec);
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
		if (CurRoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurRoleId);
		}
		num += roleInfos_.CalculateSize(_repeated_roleInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(WorldTeamPlayerFightInfo other)
	{
		if (other != null)
		{
			if (other.CurRoleId != 0)
			{
				CurRoleId = other.CurRoleId;
			}
			roleInfos_.Add((IEnumerable<WorldTeamRoleInfo>)other.roleInfos_);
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
			case 16u:
				CurRoleId = input.ReadInt32();
				break;
			case 26u:
				roleInfos_.AddEntriesFrom(ref input, _repeated_roleInfos_codec);
				break;
			}
		}
	}
}
