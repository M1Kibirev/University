#include "mainwindow.h"
#include "./ui_mainwindow.h"

#include <vector>
#include <sstream>

MainWindow::MainWindow(QWidget *parent)
    : QMainWindow(parent)
    , ui(new Ui::MainWindow)
{
    ui->setupUi(this);
}

MainWindow::~MainWindow()
{
    delete ui;
}

void MainWindow::on_kirillBox_stateChanged(int arg1)
{
    qDebug() << "on_kirillBox_stateChanged";
    if (ui->latinBox->isChecked() && ui->kirillBox->isChecked())
        ui->latinBox->setChecked(false);
}


void MainWindow::on_latinBox_stateChanged(int arg1)
{
    qDebug() << "on_latinBox_stateChanged";
    if (ui->kirillBox->isChecked() && ui->latinBox->isChecked())
        ui->kirillBox->setChecked(false);
}

void MainWindow::on_encodeButton_clicked()
{
    qDebug() << "on_encodeButton_clicked";
    mAlphabet.clear();

    mAlphabet.add(convertQStringToQCharVector(ui->inputEdit->text()));
    
    if (ui->kirillBox->isChecked())
        mAlphabet.add(alpKirill);
    
    if (ui->latinBox->isChecked())
        mAlphabet.add(alpLatin);
    
    mEncoder.setAlphabet(mAlphabet);
    mEncoder.setShift(ui->shiftEdit->text().toInt());
    
    ui->output->appendPlainText(mEncoder.encode(ui->inputEdit->text()));
}

void MainWindow::on_decodeButton_clicked()
{    
    qDebug() << "on_decodeButton_clicked";
    mAlphabet.clear();
    
    mAlphabet.add(convertQStringToQCharVector(ui->inputEdit->text()));
    
    if (ui->kirillBox->isChecked())
        mAlphabet.add(alpKirill);
    
    if (ui->latinBox->isChecked())
        mAlphabet.add(alpLatin);
    
    if (!ui->bruteBox->isChecked()) {
        mEncoder.setAlphabet(mAlphabet);
        mEncoder.setShift(ui->shiftEdit->text().toInt());
        
        ui->output->appendPlainText(mEncoder.decode(ui->inputEdit->text()));
    }
    else if (ui->bruteBox->isChecked()) {
        mEncoder.setAlphabet(mAlphabet);
        
        for (auto i = 1; i < mAlphabet.get().size(); i++) {
            mEncoder.setShift(i);
            ui->output->appendPlainText(mEncoder.decode(ui->inputEdit->text()));
        }
    }
}

std::vector<QChar> MainWindow::convertQStringToQCharVector(const QString& input) {
    qDebug() << "convertQStringToQCharVector";
    std::vector<QChar> result;

    for (const QChar& ch : input) {
        if (ch != QChar(',') && ch != QChar(' ')) {
            result.push_back(ch);
        }
    }

    return result;
}
