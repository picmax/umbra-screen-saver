using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
class Badge{
 static void Main(){
  int[] sizes={16,24,32,48,64,128,256};
  using(var file=new BinaryWriter(File.Create("Umbra.ico"))){
   file.Write((short)0);file.Write((short)1);file.Write((short)sizes.Length);
   int offset=6+16*sizes.Length;
   foreach(int n in sizes)using(var bmp=new Bitmap(n,n))using(var g=Graphics.FromImage(bmp))using(var mem=new MemoryStream()){
    g.SmoothingMode=SmoothingMode.AntiAlias;g.ScaleTransform(n/100f,n/100f);g.TranslateTransform(50,50);
    using(var shadow=new Pen(Color.FromArgb(255,7,32,28),10))
    using(var pen=new Pen(Color.FromArgb(128,255,208),5))
    using(var white=new Pen(Color.FromArgb(210,255,232),3))
    using(var fill=new SolidBrush(Color.FromArgb(7,24,24))){
     g.RotateTransform(-21);
     g.DrawEllipse(shadow,-45,-11,90,22);
     g.DrawEllipse(pen,-45,-11,90,22);
     g.DrawEllipse(shadow,-31,-31,62,62);
     g.FillEllipse(fill,-31,-31,62,62);
     g.DrawEllipse(pen,-31,-31,62,62);
     g.DrawArc(white,-45,-11,90,22,0,180);
    }
    bmp.Save(mem,ImageFormat.Png);
    file.Write((byte)n);file.Write((byte)n);file.Write((short)0);file.Write((short)1);file.Write((short)32);file.Write((int)mem.Length);file.Write(offset);
    long next=file.BaseStream.Position;file.BaseStream.Position=offset;file.Write(mem.ToArray());offset+=(int)mem.Length;file.BaseStream.Position=next;
   }
  }
 }
}
