#ifndef MAINWINDOW_H
#define MAINWINDOW_H

#include <QMainWindow>
#include <vector>

#include "alphabet.h"
#include "encoder.h"

QT_BEGIN_NAMESPACE
namespace Ui {
class MainWindow;
}
QT_END_NAMESPACE

class MainWindow : public QMainWindow
{
    Q_OBJECT

public:
    MainWindow(QWidget *parent = nullptr);
    ~MainWindow();

private slots:
    void on_kirillBox_stateChanged(int arg1);

    void on_latinBox_stateChanged(int arg1);

    void on_encodeButton_clicked();

    void on_decodeButton_clicked();

private:
    Ui::MainWindow *ui;
    
    Alphabet mAlphabet;
    
    CIPD mEncoder;
    
    std::vector<QChar> convertQStringToQCharVector(const QString& input);
    
    std::vector<QChar> alpKirill = {
        QChar(0x0410), QChar(0x0411), QChar(0x0412), QChar(0x0413), QChar(0x0414), QChar(0x0415), QChar(0x0401),
        QChar(0x0416), QChar(0x0417), QChar(0x0418), QChar(0x0419), QChar(0x041A), QChar(0x041B), QChar(0x041C),
        QChar(0x041D), QChar(0x041E), QChar(0x041F), QChar(0x0420), QChar(0x0421), QChar(0x0422), QChar(0x0423),
        QChar(0x0424), QChar(0x0425), QChar(0x0426), QChar(0x0427), QChar(0x0428), QChar(0x0429), QChar(0x042A),
        QChar(0x042B), QChar(0x042C), QChar(0x042D), QChar(0x042E), QChar(0x042F)
    };
    
    std::vector<QChar> alpLatin = {
        QChar('A'), QChar('B'), QChar('C'), QChar('D'), QChar('E'), QChar('F'), QChar('G'),
        QChar('H'), QChar('I'), QChar('J'), QChar('K'), QChar('L'), QChar('M'), QChar('N'),
        QChar('O'), QChar('P'), QChar('Q'), QChar('R'), QChar('S'), QChar('T'), QChar('U'),
        QChar('V'), QChar('W'), QChar('X'), QChar('Y'), QChar('Z')
    };
    
};
#endif // MAINWINDOW_H
