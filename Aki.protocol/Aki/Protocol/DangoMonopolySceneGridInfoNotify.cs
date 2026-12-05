using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.DangoMonopolySceneGridInfoNotify)]
public sealed class DangoMonopolySceneGridInfoNotify : IMessage<DangoMonopolySceneGridInfoNotify>, IMessage, IEquatable<DangoMonopolySceneGridInfoNotify>, IDeepCloneable<DangoMonopolySceneGridInfoNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 15;

	private int activityId_;

	public const int MainRoleEntityIdFieldNumber = 4;

	private long mainRoleEntityId_;

	public const int GridInfosFieldNumber = 7;

	private static readonly Codec<int, long> _map_gridInfos_codec = new Codec<int, long>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt64(16u, 0L), 58u);

	private readonly MapField<int, long> gridInfos_ = new MapField<int, long>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ActivityId
	{
		get
		{
			return activityId_;
		}
		set
		{
			activityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long MainRoleEntityId
	{
		get
		{
			return mainRoleEntityId_;
		}
		set
		{
			mainRoleEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, long> GridInfos => gridInfos_;

	public static DangoMonopolySceneGridInfoNotify Create()
	{
		return new DangoMonopolySceneGridInfoNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoMonopolySceneGridInfoNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoMonopolySceneGridInfoNotify(DangoMonopolySceneGridInfoNotify other)
		: this()
	{
		activityId_ = other.activityId_;
		mainRoleEntityId_ = other.mainRoleEntityId_;
		gridInfos_ = other.gridInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoMonopolySceneGridInfoNotify Clone()
	{
		return new DangoMonopolySceneGridInfoNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DangoMonopolySceneGridInfoNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DangoMonopolySceneGridInfoNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ActivityId != other.ActivityId)
		{
			return false;
		}
		if (MainRoleEntityId != other.MainRoleEntityId)
		{
			return false;
		}
		if (!GridInfos.Equals(other.GridInfos))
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
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (MainRoleEntityId != 0L)
		{
			num ^= MainRoleEntityId.GetHashCode();
		}
		num ^= ((object)GridInfos).GetHashCode();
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
		if (MainRoleEntityId != 0L)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(MainRoleEntityId);
		}
		gridInfos_.WriteTo(ref output, _map_gridInfos_codec);
		if (ActivityId != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(ActivityId);
		}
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (MainRoleEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(MainRoleEntityId);
		}
		num += gridInfos_.CalculateSize(_map_gridInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DangoMonopolySceneGridInfoNotify other)
	{
		if (other != null)
		{
			if (other.ActivityId != 0)
			{
				ActivityId = other.ActivityId;
			}
			if (other.MainRoleEntityId != 0L)
			{
				MainRoleEntityId = other.MainRoleEntityId;
			}
			gridInfos_.MergeFrom((IDictionary<int, long>)other.gridInfos_);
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
			case 32u:
				MainRoleEntityId = input.ReadInt64();
				break;
			case 58u:
				gridInfos_.AddEntriesFrom(ref input, _map_gridInfos_codec);
				break;
			case 120u:
				ActivityId = input.ReadInt32();
				break;
			}
		}
	}
}
