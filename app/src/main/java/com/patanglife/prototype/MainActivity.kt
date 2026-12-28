// Android prototype build verification: 2026-12-28
package com.patanglife.prototype

import android.app.Activity
import android.os.Bundle
import android.view.MotionEvent
import android.view.View
import android.content.Context
import android.graphics.Canvas
import android.graphics.Paint
import android.graphics.Path
import android.graphics.Color
import android.graphics.Typeface
import android.graphics.RectF
import android.os.Handler
import android.os.Looper
import kotlin.math.*

class MainActivity : Activity() {
 override fun onCreate(savedInstanceState: Bundle?) {
  super.onCreate(savedInstanceState)
  window.decorView.systemUiVisibility = (View.SYSTEM_UI_FLAG_FULLSCREEN or View.SYSTEM_UI_FLAG_HIDE_NAVIGATION or View.SYSTEM_UI_FLAG_IMMERSIVE_STICKY)
  setContentView(KiteGameView(this))
 }
}

private class KiteGameView(ctx: Context) : View(ctx) {
 private val p=Paint(Paint.ANTI_ALIAS_FLAG)
 private val handler=Handler(Looper.getMainLooper())
 private var kiteX=.68f; private var kiteY=.30f; private var vx=.0007f; private var vy=.0002f
 private var stringOut=.55f; private var wind=.55f; private var score=0; private var pulling=false; private var feeding=false; private var duel=false
 private var status="Hawa ka rukh dekho aur patang sambhalo!"
 private var last=System.currentTimeMillis()
 private val tick=object:Runnable { override fun run(){ updateGame(); invalidate(); handler.postDelayed(this,32) } }
 override fun onAttachedToWindow(){super.onAttachedToWindow();handler.post(tick)}
 override fun onDetachedFromWindow(){handler.removeCallbacks(tick);super.onDetachedFromWindow()}
 private fun updateGame(){
  val now=System.currentTimeMillis(); val dt=((now-last).coerceAtMost(60L)).toFloat(); last=now
  wind=(.52f+.22f*sin(now/4200.0)).toFloat()
  if(pulling){stringOut=(stringOut-.003f).coerceAtLeast(.18f);vy-=.00012f}
  if(feeding){stringOut=(stringOut+.003f).coerceAtMost(.95f);vy+=.00008f}
  vx+=(wind-.5f)*.00009f; vy+=sin(now/1600.0).toFloat()*.000018f
  kiteX+=vx*dt;kiteY+=vy*dt
  if(kiteX<.30f||kiteX>.91f)vx*=-.8f
  if(kiteY<.10f||kiteY>.62f)vy*=-.75f
  kiteX=kiteX.coerceIn(.30f,.91f);kiteY=kiteY.coerceIn(.10f,.62f)
 }
 override fun onDraw(c:Canvas){
  super.onDraw(c);val w=width.toFloat();val h=height.toFloat()
  p.style=Paint.Style.FILL;p.color=Color.rgb(105,190,232);c.drawRect(0f,0f,w,h,p)
  p.color=Color.rgb(255,218,105);c.drawCircle(w*.83f,h*.16f,h*.07f,p)
  p.color=Color.rgb(238,246,245)
  for(i in 0..3){val x=w*(.12f+i*.23f);c.drawOval(x,h*(.14f+(i%2)*.08f),x+w*.11f,h*(.19f+(i%2)*.08f),p)}
  p.color=Color.rgb(125,170,91);c.drawRect(0f,h*.57f,w,h,p)
  p.color=Color.rgb(91,139,65);val field=Path().apply{moveTo(0f,h*.75f);lineTo(w*.32f,h*.63f);lineTo(w*.58f,h);lineTo(0f,h);close()};c.drawPath(field,p)
  p.color=Color.rgb(178,146,91);c.drawRect(0f,h*.88f,w,h,p)
  for(i in 0..6){val x=w*(.05f+i*.15f);p.color=Color.rgb(91,105,54);c.drawCircle(x,h*.57f,w*.018f,p);p.color=Color.rgb(105,75,49);c.drawRect(x-w*.004f,h*.56f,x+w*.004f,h*.65f,p)}
  drawFriend(c,w*.18f,h*.72f,Color.rgb(42,68,133));drawFriend(c,w*.27f,h*.74f,Color.rgb(180,55,48));drawFriend(c,w*.36f,h*.72f,Color.rgb(232,174,55))
  p.color=Color.WHITE;p.strokeWidth=2.2f;p.style=Paint.Style.STROKE;c.drawLine(w*.18f,h*.75f,w*kiteX,h*kiteY,p);p.style=Paint.Style.FILL
  val kx=w*kiteX;val ky=h*kiteY;val z=min(w,h)*.045f
  val kite=Path().apply{moveTo(kx,ky-z);lineTo(kx+z*.72f,ky);lineTo(kx,ky+z);lineTo(kx-z*.72f,ky);close()}
  p.color=Color.rgb(224,35,46);c.drawPath(kite,p)
  p.color=Color.rgb(255,222,75);p.strokeWidth=3f;p.style=Paint.Style.STROKE;c.drawLine(kx,ky-z,kx,ky+z,p);c.drawLine(kx-z*.72f,ky,kx+z*.72f,ky,p);p.style=Paint.Style.FILL
  p.color=Color.argb(175,10,25,35);c.drawRoundRect(RectF(18f,16f,w*.46f,h*.18f),18f,18f,p)
  text(c,"PATANG LIFE  •  FIELD DEMO",32f,48f,Color.WHITE,22f,true)
  text(c,"Hawa: ${(wind*100).roundToInt()}%     Dor: ${(stringOut*100).roundToInt()}%     Score: $score",32f,80f,Color.WHITE,17f,false)
  text(c,status,32f,h*.30f,Color.WHITE,18f,true)
  button(c,RectF(w*.04f,h*.79f,w*.20f,h*.95f),"DOR KHEENCHO",Color.rgb(36,93,155))
  button(c,RectF(w*.22f,h*.79f,w*.40f,h*.95f),"DOR CHHODO",Color.rgb(40,132,83))
  button(c,RectF(w*.76f,h*.79f,w*.96f,h*.95f),if(duel)"PECH BAND" else "PECH LAGAO",Color.rgb(174,57,48))
  text(c,"Dabakar rakhein: dor kheenchna / chhodna",w*.50f,h*.965f,Color.WHITE,13f,false,Paint.Align.CENTER)
 }
 private fun drawFriend(c:Canvas,x:Float,y:Float,color:Int){p.color=color;c.drawCircle(x,y-height*.035f,height*.012f,p);c.drawRoundRect(x-height*.012f,y-height*.025f,x+height*.012f,y+height*.035f,8f,8f,p);p.color=Color.DKGRAY;p.strokeWidth=3f;c.drawLine(x,y+height*.03f,x-height*.012f,y+height*.065f,p);c.drawLine(x,y+height*.03f,x+height*.014f,y+height*.065f,p)}
 private fun text(c:Canvas,s:String,x:Float,y:Float,color:Int,size:Float,bold:Boolean,align:Paint.Align=Paint.Align.LEFT){p.color=color;p.textSize=size;p.typeface=if(bold)Typeface.create("sans-serif",Typeface.BOLD)else Typeface.create("sans-serif",Typeface.NORMAL);p.textAlign=align;c.drawText(s,x,y,p)}
 private fun button(c:Canvas,r:RectF,label:String,color:Int){p.color=Color.argb(225,10,20,25);c.drawRoundRect(RectF(r.left-3,r.top-3,r.right+3,r.bottom+3),18f,18f,p);p.color=color;c.drawRoundRect(r,16f,16f,p);text(c,label,r.centerX(),r.centerY()+6f,Color.WHITE,16f,true,Paint.Align.CENTER)}
 override fun onTouchEvent(e:MotionEvent):Boolean{
  val x=e.x/width.toFloat();val y=e.y/height.toFloat()
  when(e.action){
   MotionEvent.ACTION_DOWN,MotionEvent.ACTION_MOVE->{pulling=x in .04f.. .20f&&y>.77f;feeding=x in .22f.. .40f&&y>.77f;if(e.action==MotionEvent.ACTION_DOWN&&x>.75f&&y>.77f){duel=!duel;status=if(duel)"Dost ki patang se pech lag gaya!" else "Pech khatam! Phir se udao."};return true}
   MotionEvent.ACTION_UP->{pulling=false;feeding=false;if(x in .22f.. .40f&&y>.77f){score+=2;status="Patang ko aur unchai mil rahi hai!"};return true}
  };return true
 }
}
