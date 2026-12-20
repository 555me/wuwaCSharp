using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SceneRoadSyncNotify)]
public sealed class SceneRoadSyncNotify : IMessage<SceneRoadSyncNotify>, IMessage, IEquatable<SceneRoadSyncNotify>, IDeepCloneable<SceneRoadSyncNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SceneIdFieldNumber = 1;

	private string sceneId_ = "";

	public const int InstanceIdFieldNumber = 11;

	private int instanceId_;

	public const int EnabledRoadsFieldNumber = 15;

	private static readonly FieldCodec<int> _repeated_enabledRoads_codec = FieldCodec.ForInt32(122u);

	private readonly RepeatedField<int> enabledRoads_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string SceneId
	{
		get
		{
			return sceneId_;
		}
		set
		{
			sceneId_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int InstanceId
	{
		get
		{
			return instanceId_;
		}
		set
		{
			instanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> EnabledRoads => enabledRoads_;

	public static SceneRoadSyncNotify Create()
	{
		return new SceneRoadSyncNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneRoadSyncNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneRoadSyncNotify(SceneRoadSyncNotify other)
		: this()
	{
		sceneId_ = other.sceneId_;
		instanceId_ = other.instanceId_;
		enabledRoads_ = other.enabledRoads_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneRoadSyncNotify Clone()
	{
		return new SceneRoadSyncNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SceneRoadSyncNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SceneRoadSyncNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SceneId != other.SceneId)
		{
			return false;
		}
		if (InstanceId != other.InstanceId)
		{
			return false;
		}
		if (!enabledRoads_.Equals(other.enabledRoads_))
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
		if (SceneId.Length != 0)
		{
			num ^= SceneId.GetHashCode();
		}
		if (InstanceId != 0)
		{
			num ^= InstanceId.GetHashCode();
		}
		num ^= ((object)enabledRoads_).GetHashCode();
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
		if (SceneId.Length != 0)
		{
			output.WriteRawTag((byte)10);
			output.WriteString(SceneId);
		}
		if (InstanceId != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(InstanceId);
		}
		enabledRoads_.WriteTo(ref output, _repeated_enabledRoads_codec);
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
		if (SceneId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SceneId);
		}
		if (InstanceId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InstanceId);
		}
		num += enabledRoads_.CalculateSize(_repeated_enabledRoads_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SceneRoadSyncNotify other)
	{
		if (other != null)
		{
			if (other.SceneId.Length != 0)
			{
				SceneId = other.SceneId;
			}
			if (other.InstanceId != 0)
			{
				InstanceId = other.InstanceId;
			}
			enabledRoads_.Add((IEnumerable<int>)other.enabledRoads_);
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
			case 10u:
				SceneId = input.ReadString();
				break;
			case 88u:
				InstanceId = input.ReadInt32();
				break;
			case 120u:
			case 122u:
				enabledRoads_.AddEntriesFrom(ref input, _repeated_enabledRoads_codec);
				break;
			}
		}
	}
}
