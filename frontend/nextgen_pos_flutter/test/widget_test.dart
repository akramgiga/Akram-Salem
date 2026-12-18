import 'package:flutter_test/flutter_test.dart';
import 'package:nextgen_pos_flutter/main.dart';
void main() {
  testWidgets('Arabic home hub renders RTL labels', (tester) async {
    await tester.pumpWidget(const NextGenApp());
    expect(find.text('نظام نقاط البيع والإدارة'), findsOneWidget);
    expect(find.text('نقطة البيع'), findsOneWidget);
  });
}
