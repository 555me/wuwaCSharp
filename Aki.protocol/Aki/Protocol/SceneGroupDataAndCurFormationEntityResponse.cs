using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SceneGroupDataAndCurFormationEntityResponse)]
public sealed class SceneGroupDataAndCurFormationEntityResponse : IMessage<SceneGroupDataAndCurFormationEntityResponse>, IMessage, IEquatable<SceneGroupDataAndCurFormationEntityResponse>, IDeepCloneable<SceneGroupDataAndCurFormationEntityResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PlayerSceneGroupDataListFieldNumber = 12;

	private static readonly FieldCodec<PlayerSceneGroupDataList> _repeated_playerSceneGroupDataList_codec = FieldCodec.ForMessage<PlayerSceneGroupDataList>(98u, Aki.Protocol.PlayerSceneGroupDataList.Parser);

	private readonly RepeatedField<PlayerSceneGroupDataList> playerSceneGroupDataList_ = new RepeatedField<PlayerSceneGroupDataList>();

	public const int CurFormationRoleEntitysFieldNumber = 15;

	private static readonly FieldCodec<EntityPb> _repeated_curFormationRoleEntitys_codec = FieldCodec.ForMessage<EntityPb>(122u, EntityPb.Parser);

	private readonly RepeatedField<EntityPb> curFormationRoleEntitys_ = new RepeatedField<EntityPb>();

	public const int ErrorCodeFieldNumber = 1;

	private ErrorCode errorCode_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PlayerSceneGroupDataList> PlayerSceneGroupDataList => playerSceneGroupDataList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<EntityPb> CurFormationRoleEntitys => curFormationRoleEntitys_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode ErrorCode
	{
		get
		{
			return errorCode_;
		}
		set
		{
			errorCode_ = value;
		}
	}

	public static SceneGroupDataAndCurFormationEntityResponse Create()
	{
		return new SceneGroupDataAndCurFormationEntityResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneGroupDataAndCurFormationEntityResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneGroupDataAndCurFormationEntityResponse(SceneGroupDataAndCurFormationEntityResponse other)
		: this()
	{
		playerSceneGroupDataList_ = other.playerSceneGroupDataList_.Clone();
		curFormationRoleEntitys_ = other.curFormationRoleEntitys_.Clone();
		errorCode_ = other.errorCode_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneGroupDataAndCurFormationEntityResponse Clone()
	{
		return new SceneGroupDataAndCurFormationEntityResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SceneGroupDataAndCurFormationEntityResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SceneGroupDataAndCurFormationEntityResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!playerSceneGroupDataList_.Equals(other.playerSceneGroupDataList_))
		{
			return false;
		}
		if (!curFormationRoleEntitys_.Equals(other.curFormationRoleEntitys_))
		{
			return false;
		}
		if (ErrorCode != other.ErrorCode)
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
		num ^= ((object)playerSceneGroupDataList_).GetHashCode();
		num ^= ((object)curFormationRoleEntitys_).GetHashCode();
		if (ErrorCode != ErrorCode.Success)
		{
			num ^= ErrorCode.GetHashCode();
		}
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
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)8);
			output.WriteEnum((int)ErrorCode);
		}
		playerSceneGroupDataList_.WriteTo(ref output, _repeated_playerSceneGroupDataList_codec);
		curFormationRoleEntitys_.WriteTo(ref output, _repeated_curFormationRoleEntitys_codec);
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
		num += playerSceneGroupDataList_.CalculateSize(_repeated_playerSceneGroupDataList_codec);
		num += curFormationRoleEntitys_.CalculateSize(_repeated_curFormationRoleEntitys_codec);
		if (ErrorCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ErrorCode);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SceneGroupDataAndCurFormationEntityResponse other)
	{
		if (other != null)
		{
			playerSceneGroupDataList_.Add((IEnumerable<PlayerSceneGroupDataList>)other.playerSceneGroupDataList_);
			curFormationRoleEntitys_.Add((IEnumerable<EntityPb>)other.curFormationRoleEntitys_);
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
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
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 98u:
				playerSceneGroupDataList_.AddEntriesFrom(ref input, _repeated_playerSceneGroupDataList_codec);
				break;
			case 122u:
				curFormationRoleEntitys_.AddEntriesFrom(ref input, _repeated_curFormationRoleEntitys_codec);
				break;
			}
		}
	}
}
