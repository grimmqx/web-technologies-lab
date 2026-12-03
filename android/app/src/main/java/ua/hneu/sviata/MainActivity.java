// Створення Android-застосунку «Свята в Україні»
// Виконав: Пасечніченко Владислав, група 6.04.G20.010.25.1
// Дата виконання: 03.12.2026

package ua.hneu.sviata;

import android.app.Activity;
import android.os.Bundle;
import android.view.View;
import android.widget.Button;
import android.widget.LinearLayout;
import android.widget.TextView;

/** Навчальний застосунок «Свята в Україні»: кнопка показує дату обраного свята. */
public class MainActivity extends Activity {
    private static final String[][] HOLIDAYS = {
        {"День вишиванки", "третій четвер травня"},
        {"День Незалежності", "24 серпня"},
        {"День Соборності", "22 січня"},
    };

    @Override
    protected void onCreate(Bundle state) {
        super.onCreate(state);
        LinearLayout root = new LinearLayout(this);
        root.setOrientation(LinearLayout.VERTICAL);
        root.setPadding(48, 96, 48, 48);
        final TextView result = new TextView(this);
        result.setTextSize(22);
        result.setText("Оберіть свято");
        root.addView(result);
        for (final String[] holiday : HOLIDAYS) {
            Button button = new Button(this);
            button.setText(holiday[0]);
            button.setOnClickListener(new View.OnClickListener() {
                @Override
                public void onClick(View v) {
                    result.setText(holiday[0] + ": " + holiday[1]);
                }
            });
            root.addView(button);
        }
        setContentView(root);
    }
}
