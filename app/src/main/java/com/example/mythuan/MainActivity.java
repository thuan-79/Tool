package com.example.mythuan;

import android.os.Bundle;
import android.view.Gravity;
import android.widget.TextView;
import android.widget.LinearLayout;
import androidx.appcompat.app.AppCompatActivity;

public class MainActivity extends AppCompatActivity {

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);

        // Tạo một LinearLayout để chứa TextView
        LinearLayout linearLayout = new LinearLayout(this);
        linearLayout.setGravity(Gravity.CENTER);

        // Tạo một đối tượng TextView mới
        TextView textView = new TextView(this);

        // Đặt nội dung, kích thước và màu sắc cho TextView
        textView.setText("I LOVE DA NANG");
        textView.setTextSize(30);

        // Thêm TextView vào LinearLayout
        linearLayout.addView(textView);

        // Hiển thị LinearLayout ra màn hình
        setContentView(linearLayout);
    }
}
