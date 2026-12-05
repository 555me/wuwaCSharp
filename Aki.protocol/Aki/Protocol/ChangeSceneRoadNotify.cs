using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ChangeSceneRoadNotify)]
public sealed class ChangeSceneRoadNotify : IMessage<ChangeSceneRoadNotify>, IMessage, IEquatable<ChangeSceneRoadNotify>, IDeepCloneable<ChangeSceneRoadNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SceneIdFieldNumber = 14;

	private string sceneId_ = "";

	public const int EnabledRoadsFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_enabledRoads_codec = FieldCodec.ForInt32(90u);

	private readonly RepeatedField<int> enabledRoads_ = new RepeatedField<int>();

	public const int IsEnableFieldNumber = 6;

	private bool isEnable_;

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
	public RepeatedField<int> EnabledRoads => enabledRoads_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsEnable
	{
		get
		{
			return isEnable_;
		}
		set
		{
			isEnable_ = value;
		}
	}

	public static ChangeSceneRoadNotify Create()
	{
		return new ChangeSceneRoadNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChangeSceneRoadNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChangeSceneRoadNotify(ChangeSceneRoadNotify other)
		: this()
	{
		sceneId_ = other.sceneId_;
		enabledRoads_ = other.enabledRoads_.Clone();
		isEnable_ = other.isEnable_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChangeSceneRoadNotify Clone()
	{
		return new ChangeSceneRoadNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ChangeSceneRoadNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ChangeSceneRoadNotify other)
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
		if (!enabledRoads_.Equals(other.enabledRoads_))
		{
			return false;
		}
		if (IsEnable != other.IsEnable)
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
		num ^= ((object)enabledRoads_).GetHashCode();
		if (IsEnable)
		{
			num ^= IsEnable.GetHashCode();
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
		if (IsEnable)
		{
			output.WriteRawTag((byte)48);
			output.WriteBool(IsEnable);
		}
		enabledRoads_.WriteTo(ref output, _repeated_enabledRoads_codec);
		if (SceneId.Length != 0)
		{
			output.WriteRawTag((byte)114);
			output.WriteString(SceneId);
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
		if (SceneId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SceneId);
		}
		num += enabledRoads_.CalculateSize(_repeated_enabledRoads_codec);
		if (IsEnable)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ChangeSceneRoadNotify other)
	{
		if (other != null)
		{
			if (other.SceneId.Length != 0)
			{
				SceneId = other.SceneId;
			}
			enabledRoads_.Add((IEnumerable<int>)other.enabledRoads_);
			if (other.IsEnable)
			{
				IsEnable = other.IsEnable;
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
			case 48u:
				IsEnable = input.ReadBool();
				break;
			case 88u:
			case 90u:
				enabledRoads_.AddEntriesFrom(ref input, _repeated_enabledRoads_codec);
				break;
			case 114u:
				SceneId = input.ReadString();
				break;
			}
		}
	}
}
