<h1 align="center">🔍 Revit Worksharing Info (R24)</h1>

<p align="center">
  <strong>เครื่องมือตรวจสอบข้อมูล Worksharing ในระดับ Element แบบ Real-time สำหรับ Autodesk Revit 2024 ช่วยให้รู้ได้ทันทีว่าใครเป็นคนสร้างหรือแก้ไขโมเดลชิ้นไหน</strong>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/Revit%20API-2024-blue?style=for-the-badge&logo=autodesk" alt="Revit 2024">
  <img src="https://img.shields.io/badge/Language-C%23-239120?style=for-the-badge&logo=c-sharp" alt="C#">
  <img src="https://img.shields.io/badge/UI-WPF-512BD4?style=for-the-badge" alt="WPF">
</p>

---

## 💡 ภาพรวม (Overview)
เครื่องมือ **Revit Worksharing Info** จะช่วยให้ผู้ประสานงาน BIM (BIM Coordinators) หรือผู้ใช้งานในทีมสามารถตรวจสอบข้อมูลเชิงลึกของการทำงานร่วมกัน (Worksharing) ในแต่ละ Element ได้อย่างสะดวก ผ่านหน้าต่าง Modeless UI ที่คอยอัปเดตข้อมูลอัตโนมัติตามโมเดลที่ถูกเลือก 

ไม่ต้องเสียเวลาไปเปิด Tooltip หรือเปิดตารางให้ยุ่งยาก เพียงแค่คลิกที่โมเดล ก็รู้ได้ทันทีว่าใครคือ Creator หรือใครเป็นผู้ปรับปรุงล่าสุด!

## ✨ ฟีเจอร์หลัก (Key Features)
- 🚀 **ตรวจสอบแบบ Real-time:** ดึงข้อมูลทันทีเมื่อมีการเลือก Element บนโมเดล โดยทำงานอยู่บนหน้าต่าง Modeless ที่สามารถเปิดทิ้งไว้ได้
- 🎯 **แสดงข้อมูล Worksharing ครบถ้วน:**
  - **Creator:** ผู้ที่สร้าง Element ชิ้นนั้นๆ
  - **Last Modified By:** ผู้ที่ทำการแก้ไข Element นั้นเป็นคนล่าสุด
  - **Current Owner:** ผู้ที่ถือสิทธิ์ (Ownership) ของ Element อยู่ในปัจจุบัน
- 🔄 **Auto-Polling:** ตรวจจับการเปลี่ยนการเลือก (Selection Change) ในระยะเวลา 500ms อัตโนมัติอย่างรวดเร็วและปลอดภัยผ่าน `IExternalEventHandler`
- 🎨 **UI ทันสมัย:** ดีไซน์ด้วยโทน MTC Clean Gray ตัดกับ Pink/Rose Accents ทำให้ดูสบายตาและใช้งานง่าย

## 🛠️ การติดตั้ง (Installation)
1. Build โปรเจกต์ด้วย Visual Studio
2. คัดลอกโฟลเดอร์ `Release` หรือไฟล์ `.dll` ไปยังโฟลเดอร์ Add-ins ของ Revit
3. นำไฟล์ `RevitWorksharingInfo_R24.addin` ไปวางไว้ที่:
   `%APPDATA%\Autodesk\Revit\Addins\2024`
4. ตรวจสอบพาธ `<Assembly>` ในไฟล์ `.addin` ให้ชี้ไปยังตำแหน่งไฟล์ `.dll` ของโปรเจกต์
5. ปิดและเปิด Autodesk Revit 2024 ใหม่อีกครั้ง

## 🚀 วิธีใช้งาน (How to Use)
1. เปิดโมเดล Revit 2024 ของคุณที่เป็น Workshared Model
2. ไปที่แท็บ Ribbon: **`MTC Tools`**
3. ในพาเนล **`Worksharing`** ให้คลิกปุ่ม **`Worksharing Info`**
4. หน้าต่างเครื่องมือจะปรากฏขึ้น 
5. เพียงแค่ **คลิกเลือก (Select)** Element ต่างๆ ในวิว ข้อมูลสถานะของโมเดลชิ้นนั้น (Creator, Last Modified By, Current Owner) จะแสดงในหน้าต่างทันที!

## 🧑💻 ประวัติการพัฒนา (Development Log)
โปรเจกต์นี้มีไฟล์บันทึกการอัปเดต (`CHANGELOG.md`) (ใช้เป็นการภายใน) เพื่อใช้ติดตามฟีเจอร์และอัปเดตต่างๆ เช่น การพัฒนา UI, การทำ IExternalEventHandler และการกำหนดระยะเวลา DispatcherTimer

---
*พัฒนาด้วย ❤️ เพื่อยกระดับการทำงานสาย BIM*
